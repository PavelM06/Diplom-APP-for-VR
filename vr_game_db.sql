-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Хост: 127.0.0.1
-- Время создания: Май 14 2026 г., 22:56
-- Версия сервера: 10.4.32-MariaDB
-- Версия PHP: 8.0.30

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- База данных: `vr_game_db`
--

-- --------------------------------------------------------

--
-- Структура таблицы `game_runs`
--

CREATE TABLE `game_runs` (
  `id` int(11) NOT NULL,
  `user_id` int(11) NOT NULL,
  `started_at` datetime NOT NULL DEFAULT current_timestamp(),
  `last_completed_room` int(11) NOT NULL DEFAULT 0,
  `is_finished` tinyint(1) NOT NULL DEFAULT 0,
  `ended_at` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Структура таблицы `inventory`
--

CREATE TABLE `inventory` (
  `id` int(11) NOT NULL,
  `run_id` int(11) NOT NULL,
  `user_id` int(11) NOT NULL,
  `login` varchar(50) NOT NULL,
  `room_1_trophy` tinyint(1) NOT NULL DEFAULT 0,
  `room_2_trophy` tinyint(1) NOT NULL DEFAULT 0,
  `room_3_trophy` tinyint(1) NOT NULL DEFAULT 0,
  `room_4_trophy` tinyint(1) NOT NULL DEFAULT 0,
  `main_trophy` tinyint(1) NOT NULL DEFAULT 0
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Структура таблицы `room_1`
--

CREATE TABLE `room_1` (
  `id` int(11) NOT NULL,
  `run_id` int(11) NOT NULL,
  `user_id` int(11) NOT NULL,
  `login` varchar(50) NOT NULL,
  `time_taken` decimal(10,2) NOT NULL DEFAULT 0.00,
  `mistakes_count` int(11) NOT NULL DEFAULT 0,
  `is_completed` tinyint(1) NOT NULL DEFAULT 0,
  `trophy_received` tinyint(1) NOT NULL DEFAULT 0,
  `achievement` varchar(100) NOT NULL DEFAULT 'Первые шаги',
  `completed_at` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Структура таблицы `room_2`
--

CREATE TABLE `room_2` (
  `id` int(11) NOT NULL,
  `run_id` int(11) NOT NULL,
  `user_id` int(11) NOT NULL,
  `login` varchar(50) NOT NULL,
  `time_taken` decimal(10,2) NOT NULL DEFAULT 0.00,
  `mistakes_count` int(11) NOT NULL DEFAULT 0,
  `is_completed` tinyint(1) NOT NULL DEFAULT 0,
  `trophy_received` tinyint(1) NOT NULL DEFAULT 0,
  `achievement` varchar(100) NOT NULL DEFAULT 'Любопытный ум',
  `completed_at` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Структура таблицы `room_3`
--

CREATE TABLE `room_3` (
  `id` int(11) NOT NULL,
  `run_id` int(11) NOT NULL,
  `user_id` int(11) NOT NULL,
  `login` varchar(50) NOT NULL,
  `time_taken` decimal(10,2) NOT NULL DEFAULT 0.00,
  `mistakes_count` int(11) NOT NULL DEFAULT 0,
  `is_completed` tinyint(1) NOT NULL DEFAULT 0,
  `trophy_received` tinyint(1) NOT NULL DEFAULT 0,
  `achievement` varchar(100) NOT NULL DEFAULT 'Логика без ошибок',
  `completed_at` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Структура таблицы `room_4`
--

CREATE TABLE `room_4` (
  `id` int(11) NOT NULL,
  `run_id` int(11) NOT NULL,
  `user_id` int(11) NOT NULL,
  `login` varchar(50) NOT NULL,
  `time_taken` decimal(10,2) NOT NULL DEFAULT 0.00,
  `mistakes_count` int(11) NOT NULL DEFAULT 0,
  `is_completed` tinyint(1) NOT NULL DEFAULT 0,
  `trophy_received` tinyint(1) NOT NULL DEFAULT 0,
  `achievement` varchar(100) NOT NULL DEFAULT 'Виртуальный гений',
  `completed_at` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Структура таблицы `room_5`
--

CREATE TABLE `room_5` (
  `id` int(11) NOT NULL,
  `run_id` int(11) NOT NULL,
  `user_id` int(11) NOT NULL,
  `login` varchar(50) NOT NULL,
  `is_finished` tinyint(1) NOT NULL DEFAULT 0,
  `completed_at` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Структура таблицы `users`
--

CREATE TABLE `users` (
  `id` int(11) NOT NULL,
  `login` varchar(50) NOT NULL,
  `password` varchar(255) NOT NULL,
  `created_at` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Индексы сохранённых таблиц
--

--
-- Индексы таблицы `game_runs`
--
ALTER TABLE `game_runs`
  ADD PRIMARY KEY (`id`),
  ADD KEY `idx_user_progress` (`user_id`,`is_finished`);

--
-- Индексы таблицы `inventory`
--
ALTER TABLE `inventory`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `unique_run` (`run_id`),
  ADD KEY `user_id` (`user_id`);

--
-- Индексы таблицы `room_1`
--
ALTER TABLE `room_1`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `unique_run` (`run_id`),
  ADD KEY `user_id` (`user_id`);

--
-- Индексы таблицы `room_2`
--
ALTER TABLE `room_2`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `unique_run` (`run_id`),
  ADD KEY `user_id` (`user_id`);

--
-- Индексы таблицы `room_3`
--
ALTER TABLE `room_3`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `unique_run` (`run_id`),
  ADD KEY `user_id` (`user_id`);

--
-- Индексы таблицы `room_4`
--
ALTER TABLE `room_4`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `unique_run` (`run_id`),
  ADD KEY `user_id` (`user_id`);

--
-- Индексы таблицы `room_5`
--
ALTER TABLE `room_5`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `unique_run` (`run_id`),
  ADD KEY `user_id` (`user_id`);

--
-- Индексы таблицы `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `unique_login` (`login`);

--
-- AUTO_INCREMENT для сохранённых таблиц
--

--
-- AUTO_INCREMENT для таблицы `game_runs`
--
ALTER TABLE `game_runs`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT для таблицы `inventory`
--
ALTER TABLE `inventory`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT для таблицы `room_1`
--
ALTER TABLE `room_1`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT для таблицы `room_2`
--
ALTER TABLE `room_2`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT для таблицы `room_3`
--
ALTER TABLE `room_3`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT для таблицы `room_4`
--
ALTER TABLE `room_4`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT для таблицы `room_5`
--
ALTER TABLE `room_5`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT для таблицы `users`
--
ALTER TABLE `users`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT;

--
-- Ограничения внешнего ключа сохраненных таблиц
--

--
-- Ограничения внешнего ключа таблицы `game_runs`
--
ALTER TABLE `game_runs`
  ADD CONSTRAINT `game_runs_ibfk_1` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE;

--
-- Ограничения внешнего ключа таблицы `inventory`
--
ALTER TABLE `inventory`
  ADD CONSTRAINT `inventory_ibfk_1` FOREIGN KEY (`run_id`) REFERENCES `game_runs` (`id`) ON DELETE CASCADE,
  ADD CONSTRAINT `inventory_ibfk_2` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE;

--
-- Ограничения внешнего ключа таблицы `room_1`
--
ALTER TABLE `room_1`
  ADD CONSTRAINT `room_1_ibfk_1` FOREIGN KEY (`run_id`) REFERENCES `game_runs` (`id`) ON DELETE CASCADE,
  ADD CONSTRAINT `room_1_ibfk_2` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE;

--
-- Ограничения внешнего ключа таблицы `room_2`
--
ALTER TABLE `room_2`
  ADD CONSTRAINT `room_2_ibfk_1` FOREIGN KEY (`run_id`) REFERENCES `game_runs` (`id`) ON DELETE CASCADE,
  ADD CONSTRAINT `room_2_ibfk_2` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE;

--
-- Ограничения внешнего ключа таблицы `room_3`
--
ALTER TABLE `room_3`
  ADD CONSTRAINT `room_3_ibfk_1` FOREIGN KEY (`run_id`) REFERENCES `game_runs` (`id`) ON DELETE CASCADE,
  ADD CONSTRAINT `room_3_ibfk_2` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE;

--
-- Ограничения внешнего ключа таблицы `room_4`
--
ALTER TABLE `room_4`
  ADD CONSTRAINT `room_4_ibfk_1` FOREIGN KEY (`run_id`) REFERENCES `game_runs` (`id`) ON DELETE CASCADE,
  ADD CONSTRAINT `room_4_ibfk_2` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE;

--
-- Ограничения внешнего ключа таблицы `room_5`
--
ALTER TABLE `room_5`
  ADD CONSTRAINT `room_5_ibfk_1` FOREIGN KEY (`run_id`) REFERENCES `game_runs` (`id`) ON DELETE CASCADE,
  ADD CONSTRAINT `room_5_ibfk_2` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
