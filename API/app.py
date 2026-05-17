import tkinter as tk
from tkinter import ttk, messagebox, scrolledtext
from flask import Flask, request, jsonify
from flask_cors import CORS
import threading
import sys
import re
from database import DatabaseManager
from datetime import datetime

active_players = {}
gui_instance = None


class LogRedirector:
    def __init__(self, text_widget, gui_instance):
        self.text_widget = text_widget
        self.gui = gui_instance

    def write(self, message):
        if message.strip():
            timestamp = datetime.now().strftime("%H:%M:%S")
            full_line = f"[{timestamp}] {message.strip()}\n"
            self.gui.log_history.append(full_line)
            self.gui.root.after(0, self._update_ui, full_line)

    def _update_ui(self, line):
        filter_login = self.gui.filter_login_var.get().strip().lower()
        if not filter_login or filter_login in line.lower():
            self.text_widget.config(state='normal')
            self.text_widget.insert('end', line)
            self.text_widget.see('end')
            self.text_widget.config(state='disabled')

    def flush(self):
        pass


def log_action(message):
    timestamp = datetime.now().strftime("%Y-%m-%d %H:%M:%S")
    log_message = f"📜 [ЛОГ] {timestamp} | {message}\n"
    print(log_message, end='')


app = Flask(__name__)
CORS(app)
db_manager = DatabaseManager()


@app.before_request
def log_all_requests():
    if request.path.startswith('/api/'):
        log_action(f"📩 Входящий запрос: {request.method} {request.path}")
        if request.form:
            log_action(f"    Данные: {dict(request.form)}")


@app.route('/api/auth', methods=['POST'])
def api_auth():
    login = request.form.get('login', '')
    password = request.form.get('password', '')
    log_action(f"🔐 Авторизация: login={login}")

    if not db_manager.is_connected:
        log_action(f"❌ Ошибка: БД не подключена")
        return jsonify({'success': False, 'message': 'Сначала подключитесь к БД'}), 403

    success, message, user = db_manager.authenticate(login, password)
    if success:
        log_action(f"✅ {login} успешно авторизован в системе")
        return jsonify({'success': True, 'message': message, 'user': {'id': user['id'], 'login': user['login']}}), 200
    else:
        log_action(f"❌ Неверный логин/пароль для {login}")
        return jsonify({'success': False, 'message': message}), 401


@app.route('/api/register', methods=['POST'])
def api_register():
    login = request.form.get('login', '')
    password = request.form.get('password', '')
    log_action(f"📝 Регистрация: login={login}")

    if not db_manager.is_connected:
        return jsonify({'success': False, 'message': 'БД не подключена'}), 403
    if not login or not password:
        return jsonify({'success': False, 'message': 'Логин и пароль обязательны'}), 400

    try:
        success, message = db_manager.register_user(login, password)
        if success:
            log_action(f"✅ Пользователь {login} успешно зарегистрирован")
            return jsonify({'success': True, 'message': message}), 200
        else:
            log_action(f"❌ Ошибка регистрации {login}: {message}")
            return jsonify({'success': False, 'message': message}), 400
    except Exception as e:
        log_action(f"❌ Ошибка регистрации: {e}")
        return jsonify({'success': False, 'message': str(e)}), 500


@app.route('/api/start_session', methods=['POST'])
def api_start_session():
    login = request.form.get('login')
    if not db_manager.is_connected:
        return jsonify({'success': False, 'message': 'DB not connected'}), 403
    if not login:
        return jsonify({'success': False, 'message': 'Login required'}), 400

    try:
        cursor = db_manager.get_cursor(dictionary=True)
        cursor.execute("SELECT id FROM users WHERE login = %s", (login,))
        user = cursor.fetchone()
        if not user:
            cursor.close()
            return jsonify({'success': False, 'message': 'User not found'}), 404

        user_id = user['id']
        cursor.execute(
            "SELECT id, last_completed_room, started_at FROM game_runs WHERE user_id = %s AND is_finished = 0 ORDER BY started_at DESC LIMIT 1",
            (user_id,))
        existing_session = cursor.fetchone()
        cursor.close()

        if existing_session:
            run_id = existing_session['id']
            last_room = existing_session['last_completed_room']
            started_at = existing_session['started_at']
            log_action(
                f"🔄 {login} возобновил игру. Сессия ID: {run_id}. Последняя комната: {last_room}. Продолжаем с {last_room + 1}")
        else:
            cursor = db_manager.get_cursor()
            cursor.execute(
                "INSERT INTO game_runs (user_id, last_completed_room, is_finished, started_at) VALUES (%s, 0, 0, NOW())",
                (user_id,))
            db_manager.connection.commit()
            run_id = cursor.lastrowid
            last_room = 0
            started_at = datetime.now()
            cursor.close()
            log_action(f"🆕 {login} начал новую игру. Сессия ID: {run_id}. Старт с Комнаты 1")

        return jsonify(
            {'success': True, 'run_id': run_id, 'last_completed_room': last_room, 'resumed': bool(existing_session),
             'started_at': str(started_at),
             'message': 'Session resumed' if existing_session else 'New session created'}), 200
    except Exception as e:
        log_action(f"❌ Ошибка start_session: {e}")
        return jsonify({'success': False, 'message': str(e)}), 500


@app.route('/api/save_room_progress', methods=['POST'])
def api_save_room_progress():
    if not db_manager.is_connected:
        return jsonify({'success': False, 'message': 'DB not connected'}), 403

    data = request.form
    login = data.get('login', 'unknown')
    run_id = int(data.get('run_id', 0))
    room_number = int(data.get('room_number', 0))
    mistakes = int(data.get('mistakes', '0'))
    time_taken = float(data.get('time_taken', '0').replace(',', '.'))

    log_action(f"📥 Получены данные: Room={room_number}, Time={time_taken}с, Mistakes={mistakes}")

    try:
        cursor = db_manager.get_cursor(dictionary=True)
        cursor.execute("SELECT user_id FROM game_runs WHERE id = %s AND is_finished = 0", (run_id,))
        session = cursor.fetchone()
        cursor.close()

        if not session:
            return jsonify({'success': False, 'message': 'Session not found or finished'}), 404

        user_id = session['user_id']
        cursor = db_manager.get_cursor()
        cursor.execute(
            f"INSERT INTO room_{room_number} (run_id, user_id, login, time_taken, mistakes_count, is_completed, trophy_received, completed_at) VALUES (%s, %s, %s, %s, %s, TRUE, TRUE, NOW()) ON DUPLICATE KEY UPDATE time_taken=VALUES(time_taken), mistakes_count=VALUES(mistakes_count), completed_at=NOW()",
            (run_id, user_id, login, time_taken, mistakes))
        cursor.execute("UPDATE game_runs SET last_completed_room = %s WHERE id = %s", (room_number, run_id))
        cursor.execute(
            "INSERT INTO inventory (run_id, user_id, login) VALUES (%s, %s, %s) ON DUPLICATE KEY UPDATE id=id",
            (run_id, user_id, login))
        cursor.execute(f"UPDATE inventory SET room_{room_number}_trophy = TRUE WHERE run_id = %s", (run_id,))
        db_manager.connection.commit()
        cursor.close()

        log_action(
            f"🏆 {login} прошел Комнату {room_number} и ПОЛУЧИЛ ТРОФЕЙ {room_number} | Время: {time_taken}с | Ошибок: {mistakes}")
        return jsonify({'success': True, 'message': f'Room {room_number} progress saved'}), 200
    except Exception as e:
        log_action(f"❌ Ошибка сохранения комнаты {room_number}: {e}")
        return jsonify({'success': False, 'message': str(e)}), 500


@app.route('/api/finish_game', methods=['POST'])
def api_finish_game():
    if not db_manager.is_connected:
        return jsonify({'success': False, 'message': 'DB not connected'}), 403

    run_id = int(request.form.get('run_id'))
    login = request.form.get('login')
    log_action(f"🎮 {login} пытается завершить игру (Сессия {run_id})")

    try:
        cursor = db_manager.get_cursor(dictionary=True)
        cursor.execute("SELECT user_id FROM game_runs WHERE id = %s", (run_id,))
        session = cursor.fetchone()
        cursor.close()

        if not session:
            return jsonify({'success': False, 'message': 'Session not found'}), 404

        user_id = session['user_id']
        cursor = db_manager.get_cursor()
        cursor.execute(
            "INSERT INTO room_5 (run_id, user_id, login, is_finished, completed_at) VALUES (%s, %s, %s, TRUE, NOW()) ON DUPLICATE KEY UPDATE is_finished=TRUE, completed_at=NOW()",
            (run_id, user_id, login))
        cursor.execute("UPDATE game_runs SET is_finished = 1, ended_at = NOW(), last_completed_room = 5 WHERE id = %s",
                       (run_id,))
        cursor.execute("UPDATE inventory SET main_trophy = TRUE WHERE run_id = %s", (run_id,))
        db_manager.connection.commit()
        cursor.close()

        log_action(f"👑 {login} ЗАВЕРШИЛ ИГРУ! Получен ГЛАВНЫЙ ТРОФЕЙ (Комната 5). Сессия {run_id} закрыта.")
        return jsonify({'success': True, 'message': 'Game completed!'}), 200
    except Exception as e:
        log_action(f"❌ Ошибка завершения игры: {e}")
        return jsonify({'success': False, 'message': str(e)}), 500


# 🔥 НОВЫЙ ЭНДПОИНТ: Вход в комнату
@app.route('/api/room_enter', methods=['POST'])
def api_room_enter():
    login = request.form.get('login', 'unknown')
    room_number = request.form.get('room_number', '?')
    timestamp = request.form.get('timestamp', datetime.now().strftime("%Y-%m-%d %H:%M:%S"))

    log_action(f"🚪 {login} ВОШЁЛ В КОМНАТУ {room_number} (в {timestamp})")
    return jsonify({'status': 'ok'}), 200


@app.route('/api/heartbeat', methods=['POST'])
def api_heartbeat():
    login = request.form.get('login')
    if login:
        active_players[login] = datetime.now().strftime("%H:%M:%S")
    return jsonify({'status': 'ok'}), 200


@app.route('/api/status', methods=['GET'])
def api_status():
    return jsonify(
        {'status': 'online', 'database_connected': db_manager.is_connected, 'timestamp': datetime.now().isoformat()})


@app.route('/api/connect', methods=['POST'])
def api_connect():
    success, message = db_manager.connect(host=request.form.get('host', 'localhost'), user='root', password='',
                                          database='vr_game_db')
    if success:
        log_action(f"✅ Подключено к БД")
        return jsonify({'success': True, 'message': message, 'database': 'vr_game_db'}), 200
    return jsonify({'success': False, 'message': message}), 401


def run_flask():
    app.run(host='0.0.0.0', port=5000, debug=False, threaded=True)


# ==================== TKINTER GUI ====================
class DatabaseGUI:
    def __init__(self, root):
        global gui_instance
        gui_instance = self
        self.root = root
        self.root.title("VR Database Server v2.7 (Room Logs)")
        self.root.geometry("1200x950")
        self.root.resizable(True, True)

        # 🔥 Переменные для полей подключения
        self.host_var = tk.StringVar(value="localhost")
        self.user_var = tk.StringVar(value="root")
        self.password_var = tk.StringVar(value="")
        self.database_var = tk.StringVar(value="vr_game_db")

        self.filter_login_var = tk.StringVar()
        self.log_history = []

        self.create_widgets()
        self.update_status()

        self.log_text_widget = scrolledtext.ScrolledText(self.log_frame, height=15, state='disabled',
                                                         font=("Consolas", 9))
        self.log_text_widget.pack(fill="both", expand=True)
        sys.stdout = LogRedirector(self.log_text_widget, self)

    def create_widgets(self):
        conn_frame = ttk.LabelFrame(self.root, text="🔌 Подключение к БД", padding=10)
        conn_frame.pack(fill="x", padx=10, pady=5)

        ttk.Label(conn_frame, text="Host:").grid(row=0, column=0, sticky="w", padx=5, pady=2)
        ttk.Entry(conn_frame, textvariable=self.host_var, width=20).grid(row=0, column=1, padx=5, pady=2)

        ttk.Label(conn_frame, text="User:").grid(row=0, column=2, sticky="w", padx=5, pady=2)
        ttk.Entry(conn_frame, textvariable=self.user_var, width=15).grid(row=0, column=3, padx=5, pady=2)

        ttk.Label(conn_frame, text="Password:").grid(row=1, column=0, sticky="w", padx=5, pady=2)
        ttk.Entry(conn_frame, textvariable=self.password_var, width=20, show="*").grid(row=1, column=1, padx=5, pady=2)

        ttk.Label(conn_frame, text="Database:").grid(row=1, column=2, sticky="w", padx=5, pady=2)
        ttk.Entry(conn_frame, textvariable=self.database_var, width=15).grid(row=1, column=3, padx=5, pady=2)

        btn_frame = ttk.Frame(conn_frame)
        btn_frame.grid(row=2, column=0, columnspan=4, pady=10)
        ttk.Button(btn_frame, text="🔌 Подключиться", command=self.connect_db).pack(side="left", padx=5)
        ttk.Button(btn_frame, text="➕ Добавить пользователя", command=self.show_register_dialog).pack(side="left",
                                                                                                      padx=5)

        status_frame = ttk.LabelFrame(self.root, text="📊 Статус", padding=10)
        status_frame.pack(fill="x", padx=10, pady=5)
        self.status_label = ttk.Label(status_frame, text="❌ Не подключено", font=("Arial", 10, "bold"),
                                      foreground="red")
        self.status_label.pack(anchor="w")

        filter_frame = ttk.LabelFrame(self.root, text="🔍 Фильтр логов по пользователю", padding=10)
        filter_frame.pack(fill="x", padx=10, pady=5)

        ttk.Label(filter_frame, text="Логин игрока:", font=("Arial", 10, "bold")).pack(side="left", padx=5)
        ttk.Entry(filter_frame, textvariable=self.filter_login_var, width=25, font=("Arial", 11)).pack(side="left",
                                                                                                       padx=5)
        ttk.Button(filter_frame, text="🔎 Применить", command=self.apply_filter).pack(side="left", padx=5)
        ttk.Button(filter_frame, text="🔄 Показать все", command=self.reset_filter).pack(side="left", padx=5)

        self.log_frame = ttk.LabelFrame(self.root, text="📝 Журнал действий (Real-time)", padding=10)
        self.log_frame.pack(fill="both", expand=True, padx=10, pady=5)

    def apply_filter(self):
        filter_text = self.filter_login_var.get().strip().lower()
        self.log_text_widget.config(state='normal')
        self.log_text_widget.delete('1.0', 'end')
        for line in self.log_history:
            if not filter_text or filter_text in line.lower():
                self.log_text_widget.insert('end', line)
        self.log_text_widget.config(state='disabled')
        self.log_text_widget.see('end')
        print(f"🔍 Фильтр применён: '{filter_text}'\n")

    def reset_filter(self):
        self.filter_login_var.set("")
        self.apply_filter()
        print("🔄 Фильтр сброшен. Показаны все логи.\n")

    def update_status(self):
        if db_manager.is_connected:
            self.status_label.config(text="✅ Подключено к vr_game_db", foreground="green")
        else:
            self.status_label.config(text="❌ Не подключено", foreground="red")
        self.root.after(2000, self.update_status)

    def show_register_dialog(self):
        dialog = tk.Toplevel(self.root)
        dialog.title("➕ Регистрация нового пользователя")
        dialog.geometry("400x250")
        dialog.resizable(False, False)
        dialog.transient(self.root)
        dialog.grab_set()

        ttk.Label(dialog, text="Логин:", font=("Arial", 10)).pack(pady=5)
        login_entry = ttk.Entry(dialog, width=30, font=("Arial", 11))
        login_entry.pack(pady=5)

        ttk.Label(dialog, text="Пароль:", font=("Arial", 10)).pack(pady=5)
        password_entry = ttk.Entry(dialog, width=30, show="*", font=("Arial", 11))
        password_entry.pack(pady=5)

        def register_user():
            login, password = login_entry.get().strip(), password_entry.get().strip()
            if not login or not password:
                messagebox.showwarning("Внимание", "Логин и пароль не могут быть пустыми!", parent=dialog)
                return
            if not db_manager.is_connected:
                messagebox.showerror("Ошибка", "⚠️ Сначала подключитесь к базе данных!", parent=dialog)
                return
            if not re.match(r'^[a-zA-Z0-9]+$', login) or not re.match(r'^[a-zA-Z0-9]+$', password):
                messagebox.showwarning("Неверный формат", "Только латинские буквы и цифры.", parent=dialog)
                return
            threading.Thread(target=_send, daemon=True).start()

        def _send():
            try:
                import requests
                res = requests.post('http://localhost:5000/api/register',
                                    data={'login': login_entry.get().strip(), 'password': password_entry.get().strip()},
                                    timeout=5).json()
                dialog.after(0, lambda: messagebox.showinfo("Успех", f"✅ {res['message']}", parent=dialog) if res.get(
                    'success') else messagebox.showerror("Ошибка", f"❌ {res['message']}", parent=dialog))
            except Exception as e:
                dialog.after(0, lambda: messagebox.showerror("Ошибка", str(e), parent=dialog))

        btn_frame = ttk.Frame(dialog)
        btn_frame.pack(pady=20)
        ttk.Button(btn_frame, text="✅ Зарегистрировать", command=register_user).pack(side="left", padx=10)
        ttk.Button(btn_frame, text="❌ Отмена", command=dialog.destroy).pack(side="left", padx=10)

    def connect_db(self):
        host = self.host_var.get()
        user = self.user_var.get()
        password = self.password_var.get()
        database = self.database_var.get()

        # Выводим сразу в print (он перехватывается LogRedirector)
        print(f"Подключение к {host}/{database}...\n")

        success, msg = db_manager.connect(host=host, user=user, password=password, database=database)

        if success:
            messagebox.showinfo("Успех", f"✅ Подключено к {database}!")
            print(f"✓ {msg}\n")
        else:
            messagebox.showerror("Ошибка", f"❌ {msg}")
            print(f"✗ {msg}\n")


def main():
    threading.Thread(target=run_flask, daemon=True).start()
    print("✅ Flask API запущен | Фильтр логов активен | Room Enter tracking enabled\n")
    root = tk.Tk()
    DatabaseGUI(root)
    root.protocol("WM_DELETE_WINDOW", lambda: [db_manager.disconnect(), root.destroy()])
    root.mainloop()


if __name__ == "__main__":
    main()