import mysql.connector
from mysql.connector import Error
from datetime import datetime


class DatabaseManager:
    def __init__(self):
        self.connection = None
        self.is_connected = False

    def connect(self, host='localhost', user='root', password='', database='vr_game_db'):
        """Подключение к базе данных"""
        try:
            self.connection = mysql.connector.connect(
                host=host,
                user=user,
                password=password,
                database=database
            )
            if self.connection.is_connected():
                self.is_connected = True
                print(f"✓ Подключено к БД: {host}/{database}")
                return True, "Успешное подключение"
        except Error as e:
            self.is_connected = False
            print(f"✗ Ошибка подключения: {e}")
            return False, str(e)

    def disconnect(self):
        """Отключение от базы данных"""
        if self.connection and self.connection.is_connected():
            self.connection.close()
            self.is_connected = False
            print("✓ Отключено от БД")

    def get_cursor(self, dictionary=False):
        """Получить курсор для выполнения запросов"""
        if not self.is_connected or not self.connection:
            return None
        
        return self.connection.cursor(dictionary=dictionary)

    def authenticate(self, login, password):
        """Проверка логина и пароля"""
        if not self.is_connected:
            return False, "Нет подключения к БД", None

        try:
            cursor = self.connection.cursor(dictionary=True)
            query = "SELECT id, login, created_at FROM users WHERE login = %s AND password = %s"
            cursor.execute(query, (login, password))
            user = cursor.fetchone()
            cursor.close()

            if user:
                print(f"✓ Авторизация успешна: {user['login']}")
                return True, "Авторизация успешна", user
            else:
                print("✗ Неверный логин или пароль")
                return False, "Неверный логин или пароль", None

        except Error as e:
            return False, f"Ошибка БД: {e}", None

    def get_all_users(self):
        """Получить всех пользователей (для отображения в GUI)"""
        if not self.is_connected:
            return []

        try:
            cursor = self.connection.cursor(dictionary=True)
            cursor.execute("SELECT id, login, created_at FROM users ORDER BY created_at DESC")
            users = cursor.fetchall()
            cursor.close()
            return users
        except Error as e:
            print(f"Ошибка получения пользователей: {e}")
            return []

    def get_active_sessions(self):
        """Получить все активные (незавершённые) игровые сессии"""
        if not self.is_connected:
            return []

        try:
            cursor = self.connection.cursor(dictionary=True)
            query = """
                SELECT gr.id, gr.user_id, u.login, gr.last_completed_room, 
                       gr.started_at, gr.is_finished
                FROM game_runs gr
                JOIN users u ON gr.user_id = u.id
                WHERE gr.is_finished = 0
                ORDER BY gr.started_at DESC
            """
            cursor.execute(query)
            sessions = cursor.fetchall()
            cursor.close()
            return sessions
        except Error as e:
            print(f"Ошибка получения сессий: {e}")
            return []

    def get_session_by_id(self, run_id):
        """Получить информацию о конкретной сессии"""
        if not self.is_connected:
            return None

        try:
            cursor = self.connection.cursor(dictionary=True)
            query = """
                SELECT gr.id, gr.user_id, u.login, gr.last_completed_room,
                       gr.started_at, gr.is_finished, gr.ended_at
                FROM game_runs gr
                JOIN users u ON gr.user_id = u.id
                WHERE gr.id = %s
            """
            cursor.execute(query, (run_id,))
            session = cursor.fetchone()
            cursor.close()
            return session
        except Error as e:
            print(f"Ошибка получения сессии {run_id}: {e}")
            return None

    def test_connection(self, host, user, password, database='vr_game_db'):
        """Тестовое подключение без сохранения состояния"""
        try:
            conn = mysql.connector.connect(
                host=host,
                user=user,
                password=password,
                database=database
            )
            conn.close()
            return True, "Подключение успешно"
        except Error as e:
            return False, str(e)

    def register_user(self, login, password):
        """Регистрация нового пользователя"""
        if not self.is_connected:
            return False, "Нет подключения к БД"

        try:
            cursor = self.connection.cursor()

            # Проверяем, существует ли уже такой логин
            cursor.execute("SELECT id FROM users WHERE login = %s", (login,))
            if cursor.fetchone():
                cursor.close()
                return False, f"Пользователь '{login}' уже существует"

            # Создаём нового пользователя
            cursor.execute("""
                INSERT INTO users (login, password, created_at)
                VALUES (%s, %s, NOW())
            """, (login, password))

            self.connection.commit()
            cursor.close()
            return True, f"Пользователь '{login}' успешно создан"

        except Error as e:
            return False, f"Ошибка БД: {e}"