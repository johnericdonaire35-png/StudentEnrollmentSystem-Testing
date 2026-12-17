-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1:3306
-- Generation Time: Dec 17, 2026 at 07:52 AM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `student_portal`
--

-- --------------------------------------------------------

--
-- Table structure for table `activities`
--

CREATE TABLE `activities` (
  `id` int(11) NOT NULL,
  `schedule_id` int(11) NOT NULL,
  `title` varchar(150) NOT NULL,
  `description` text DEFAULT NULL,
  `due_date` datetime NOT NULL,
  `max_score` decimal(8,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `activities`
--

INSERT INTO `activities` (`id`, `schedule_id`, `title`, `description`, `due_date`, `max_score`) VALUES
(1, 1, 'Programming Exercise 1', '', '2026-12-20 00:00:00', 100.00),
(2, 5, 'Data Structures Exercise', 'Practice basic data structures.', '2026-12-25 00:00:00', 100.00),
(3, 1, 'No Description Test', '', '2026-12-28 00:00:00', 50.00),
(4, 1, 'Automation Activity TC014', 'Automated activity posting test.', '2027-01-15 00:00:00', 100.00),
(5, 5, 'Automation Activity TC018 IT102', 'Practice basic data structures.', '2027-01-25 00:00:00', 100.00),
(6, 1, 'TC021 Blank Description Test', '', '2027-01-28 00:00:00', 50.00),
(7, 1, 'Automation Activity TC014', 'Automated activity posting test.', '2027-01-15 00:00:00', 100.00),
(8, 5, 'Automation Activity TC018 IT102', 'Practice basic data structures.', '2027-01-25 00:00:00', 100.00),
(9, 1, 'TC021 Blank Description Test', '', '2027-01-28 00:00:00', 50.00),
(10, 1, 'Automation Activity TC014', 'Automated activity posting test.', '2027-01-15 00:00:00', 100.00),
(11, 5, 'Automation Activity TC018 IT102', 'Practice basic data structures.', '2027-01-25 00:00:00', 100.00),
(12, 1, 'TC021 Blank Description Test', '', '2027-01-28 00:00:00', 50.00),
(13, 1, 'Automation Activity TC014', 'Automated activity posting test.', '2027-01-15 00:00:00', 100.00),
(14, 5, 'Automation Activity TC018 IT102', 'Practice basic data structures.', '2027-01-25 00:00:00', 100.00),
(15, 1, 'TC021 Blank Description Test', '', '2027-01-28 00:00:00', 50.00),
(16, 1, 'Automation Activity TC014', 'Automated activity posting test.', '2027-01-15 00:00:00', 100.00),
(17, 5, 'Automation Activity TC018 IT102', 'Practice basic data structures.', '2027-01-25 00:00:00', 100.00),
(18, 1, 'TC021 Blank Description Test', '', '2027-01-28 00:00:00', 50.00),
(19, 1, 'Automation Activity TC014', 'Automated activity posting test.', '2027-01-15 00:00:00', 100.00),
(20, 5, 'Automation Activity TC018 IT102', 'Practice basic data structures.', '2027-01-25 00:00:00', 100.00),
(21, 1, 'TC021 Blank Description Test', '', '2027-01-28 00:00:00', 50.00),
(22, 1, 'Automation Activity TC014', 'Automated activity posting test.', '2027-01-15 00:00:00', 100.00),
(23, 5, 'Automation Activity TC018 IT102', 'Practice basic data structures.', '2027-01-25 00:00:00', 100.00),
(24, 1, 'TC021 Blank Description Test', '', '2027-01-28 00:00:00', 50.00);

-- --------------------------------------------------------

--
-- Table structure for table `class_schedules`
--

CREATE TABLE `class_schedules` (
  `id` int(11) NOT NULL,
  `course_code` varchar(30) NOT NULL,
  `course_title` varchar(150) NOT NULL,
  `schedule_time` varchar(100) NOT NULL,
  `room` varchar(50) NOT NULL,
  `units` int(11) NOT NULL,
  `capacity` int(11) NOT NULL,
  `enrolled_count` int(11) NOT NULL DEFAULT 0,
  `teacher_id` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `class_schedules`
--

INSERT INTO `class_schedules` (`id`, `course_code`, `course_title`, `schedule_time`, `room`, `units`, `capacity`, `enrolled_count`, `teacher_id`) VALUES
(1, 'IT101', 'Introduction to Programming', 'MWF 10:00 AM - 11:00 AM', 'Lab 305', 3, 40, 1, 3),
(5, 'IT102', 'Data Structures', 'TTH 2:00 PM – 3:00 PM', 'Lab 301', 3, 30, 2, 3),
(14, 'AUTO102', 'Automation Test Class', 'MWF 1:00 PM – 2:00 PM', 'Lab 399', 3, 1, 0, 3);

-- --------------------------------------------------------

--
-- Table structure for table `enrollments`
--

CREATE TABLE `enrollments` (
  `id` int(11) NOT NULL,
  `student_id` int(11) NOT NULL,
  `schedule_id` int(11) NOT NULL,
  `enrolled_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `enrollments`
--

INSERT INTO `enrollments` (`id`, `student_id`, `schedule_id`, `enrolled_at`) VALUES
(1, 1, 1, '2026-12-16 02:21:31'),
(2, 1, 5, '2026-12-16 03:03:16'),
(3, 4, 5, '2026-12-16 03:22:52');

-- --------------------------------------------------------

--
-- Table structure for table `student_grades`
--

CREATE TABLE `student_grades` (
  `id` int(11) NOT NULL,
  `student_id` int(11) NOT NULL,
  `schedule_id` int(11) NOT NULL,
  `midterm` decimal(5,2) DEFAULT NULL,
  `final_grade` decimal(5,2) DEFAULT NULL,
  `remarks` varchar(255) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `student_grades`
--

INSERT INTO `student_grades` (`id`, `student_id`, `schedule_id`, `midterm`, `final_grade`, `remarks`) VALUES
(1, 1, 1, 88.00, 95.00, 'Passed'),
(7, 1, 5, 80.00, 85.00, 'Passed'),
(8, 4, 5, 88.00, 92.00, 'Passed');

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `id` int(11) NOT NULL,
  `username` varchar(50) NOT NULL,
  `password` varchar(255) NOT NULL,
  `full_name` varchar(100) NOT NULL,
  `role` varchar(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`id`, `username`, `password`, `full_name`, `role`) VALUES
(1, 'student1', 'a1b2c3', 'student student', 'Student'),
(2, 'admin_test', 'Admin123!', 'Test Administrator', 'Admin'),
(3, 'teacher_test', 'Teacher123!', 'Test Teacher', 'Teacher'),
(4, 'capacity_test', 'Capacity123!', 'Capacity Test Student', 'Student');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `activities`
--
ALTER TABLE `activities`
  ADD PRIMARY KEY (`id`),
  ADD KEY `schedule_id` (`schedule_id`);

--
-- Indexes for table `class_schedules`
--
ALTER TABLE `class_schedules`
  ADD PRIMARY KEY (`id`),
  ADD KEY `teacher_id` (`teacher_id`);

--
-- Indexes for table `enrollments`
--
ALTER TABLE `enrollments`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `unique_enrollment` (`student_id`,`schedule_id`),
  ADD KEY `schedule_id` (`schedule_id`);

--
-- Indexes for table `student_grades`
--
ALTER TABLE `student_grades`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `unique_student_grade` (`student_id`,`schedule_id`),
  ADD KEY `schedule_id` (`schedule_id`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `username` (`username`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `activities`
--
ALTER TABLE `activities`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=25;

--
-- AUTO_INCREMENT for table `class_schedules`
--
ALTER TABLE `class_schedules`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=26;

--
-- AUTO_INCREMENT for table `enrollments`
--
ALTER TABLE `enrollments`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=27;

--
-- AUTO_INCREMENT for table `student_grades`
--
ALTER TABLE `student_grades`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=22;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `activities`
--
ALTER TABLE `activities`
  ADD CONSTRAINT `activities_ibfk_1` FOREIGN KEY (`schedule_id`) REFERENCES `class_schedules` (`id`);

--
-- Constraints for table `class_schedules`
--
ALTER TABLE `class_schedules`
  ADD CONSTRAINT `class_schedules_ibfk_1` FOREIGN KEY (`teacher_id`) REFERENCES `users` (`id`);

--
-- Constraints for table `enrollments`
--
ALTER TABLE `enrollments`
  ADD CONSTRAINT `enrollments_ibfk_1` FOREIGN KEY (`student_id`) REFERENCES `users` (`id`),
  ADD CONSTRAINT `enrollments_ibfk_2` FOREIGN KEY (`schedule_id`) REFERENCES `class_schedules` (`id`);

--
-- Constraints for table `student_grades`
--
ALTER TABLE `student_grades`
  ADD CONSTRAINT `student_grades_ibfk_1` FOREIGN KEY (`student_id`) REFERENCES `users` (`id`),
  ADD CONSTRAINT `student_grades_ibfk_2` FOREIGN KEY (`schedule_id`) REFERENCES `class_schedules` (`id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
