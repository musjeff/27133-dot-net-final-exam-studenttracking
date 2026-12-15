-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Dec 14, 2026 at 10:23 PM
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
-- Database: `studenttracking`
--

-- --------------------------------------------------------

--
-- Table structure for table `auditlog`
--

CREATE TABLE `auditlog` (
  `LogId` int(11) NOT NULL,
  `UserId` int(11) DEFAULT NULL,
  `Action` varchar(50) NOT NULL,
  `Details` varchar(200) DEFAULT NULL,
  `LogTime` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `auditlog`
--

INSERT INTO `auditlog` (`LogId`, `UserId`, `Action`, `Details`, `LogTime`) VALUES
(1, 1, 'REGISTER', 'New account: musana', '2026-11-16 16:08:30'),
(2, 1, 'LOGIN', 'musana logged in', '2026-11-16 16:08:41'),
(3, 1, 'ADD_STUDENT', 'Added jeff (ID 1)', '2026-11-16 16:10:34'),
(4, 1, 'ADD_STUDENT', 'Added musoni (ID 2)', '2026-11-16 16:11:54'),
(5, 1, 'UPDATE_STUDENT', 'Updated musoni (ID 2)', '2026-11-16 16:12:01'),
(6, 1, 'UPDATE_STUDENT', 'Updated musoni (ID 2)', '2026-11-16 16:12:11'),
(7, 2, 'REGISTER', 'New account: jean', '2026-11-16 16:15:15'),
(8, 2, 'LOGIN', 'jean logged in', '2026-11-16 16:15:19'),
(9, 2, 'ADD_STUDENT', 'Added brice (ID 3)', '2026-11-16 16:16:59'),
(10, 1, 'LOGIN', 'musana logged in', '2026-11-17 15:29:15');

-- --------------------------------------------------------

--
-- Table structure for table `courses`
--

CREATE TABLE `courses` (
  `CourseId` int(11) NOT NULL,
  `CourseCode` varchar(20) NOT NULL,
  `CourseName` varchar(100) NOT NULL,
  `Credits` int(11) NOT NULL DEFAULT 3
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `courses`
--

INSERT INTO `courses` (`CourseId`, `CourseCode`, `CourseName`, `Credits`) VALUES
(1, 'WT101', 'Web Technology', 3),
(3, 'SE103', 'Software Engineering', 3),
(7, 'ENG107', 'English', 2);

-- --------------------------------------------------------

--
-- Table structure for table `departments`
--

CREATE TABLE `departments` (
  `DepartmentId` int(11) NOT NULL,
  `DepartmentName` varchar(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `departments`
--

INSERT INTO `departments` (`DepartmentId`, `DepartmentName`) VALUES
(2, 'Computer Science'),
(1, 'Information Technology'),
(3, 'Software Engineering');

-- --------------------------------------------------------

--
-- Table structure for table `enrollments`
--

CREATE TABLE `enrollments` (
  `EnrollmentId` int(11) NOT NULL,
  `StudentId` int(11) NOT NULL,
  `CourseId` int(11) NOT NULL,
  `SemesterId` int(11) NOT NULL,
  `Mark` double NOT NULL
) ;

--
-- Dumping data for table `enrollments`
--

INSERT INTO `enrollments` (`EnrollmentId`, `StudentId`, `CourseId`, `SemesterId`, `Mark`) VALUES
(28, 2, 1, 1, 54),
(30, 2, 3, 1, 64),
(34, 2, 7, 1, 65),
(37, 3, 1, 2, 89),
(39, 3, 3, 2, 78),
(43, 3, 7, 2, 54),
(49, 4, 7, 1, 63),
(50, 5, 7, 1, 70),
(51, 6, 7, 1, 77),
(67, 4, 3, 1, 65),
(68, 5, 3, 1, 72),
(69, 6, 3, 1, 79),
(70, 4, 1, 1, 89),
(71, 5, 1, 1, 50),
(72, 6, 1, 1, 57),
(86, 8, 1, 2, 23),
(88, 8, 3, 2, 32),
(92, 8, 7, 2, 43);

-- --------------------------------------------------------

--
-- Table structure for table `semesters`
--

CREATE TABLE `semesters` (
  `SemesterId` int(11) NOT NULL,
  `SemesterName` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `semesters`
--

INSERT INTO `semesters` (`SemesterId`, `SemesterName`) VALUES
(1, '2026-2027 Semester 1'),
(2, '2026-2027 Semester 2');

-- --------------------------------------------------------

--
-- Table structure for table `students`
--

CREATE TABLE `students` (
  `StudentId` int(11) NOT NULL,
  `Name` varchar(100) NOT NULL,
  `Age` int(11) NOT NULL,
  `Email` varchar(100) NOT NULL,
  `DepartmentId` int(11) NOT NULL
) ;

--
-- Dumping data for table `students`
--

INSERT INTO `students` (`StudentId`, `Name`, `Age`, `Email`, `DepartmentId`) VALUES
(2, 'musoni', 26, 'musoni@gmail.com', 2),
(3, 'brice', 22, 'brice@gmail.com', 2),
(4, 'Alice Uwase', 20, 'alice@mail.com', 1),
(5, 'Brian Mugisha', 22, 'brian@mail.com', 2),
(6, 'Chantal Ineza', 21, 'chantal@mail.com', 3),
(8, 'musanaaa', 23, 'musanaaa@gmail.com', 2);

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `UserId` int(11) NOT NULL,
  `Username` varchar(50) NOT NULL,
  `Password` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`UserId`, `Username`, `Password`) VALUES
(1, 'musana', '123'),
(2, 'jean', '123'),
(3, 'mus', 'IJeVjqfG9HKlFPoDj7xzlA==:EkGZcrabPi7Cl+9V0yzmR1VGAJTr4pbjAmJXAP4yvJ8=');

-- --------------------------------------------------------

--
-- Stand-in structure for view `vw_studentgpa`
-- (See below for the actual view)
--
CREATE TABLE `vw_studentgpa` (
`StudentId` int(11)
,`Name` varchar(100)
,`GPA` double(19,2)
);

-- --------------------------------------------------------

--
-- Structure for view `vw_studentgpa`
--
DROP TABLE IF EXISTS `vw_studentgpa`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vw_studentgpa`  AS SELECT `s`.`StudentId` AS `StudentId`, `s`.`Name` AS `Name`, round(avg(`e`.`Mark`),2) AS `GPA` FROM (`students` `s` left join `enrollments` `e` on(`e`.`StudentId` = `s`.`StudentId`)) GROUP BY `s`.`StudentId`, `s`.`Name` ;

--
-- Indexes for dumped tables
--

--
-- Indexes for table `auditlog`
--
ALTER TABLE `auditlog`
  ADD PRIMARY KEY (`LogId`),
  ADD KEY `FK_Audit_Users` (`UserId`);

--
-- Indexes for table `courses`
--
ALTER TABLE `courses`
  ADD PRIMARY KEY (`CourseId`),
  ADD UNIQUE KEY `CourseCode` (`CourseCode`),
  ADD UNIQUE KEY `CourseName` (`CourseName`);

--
-- Indexes for table `departments`
--
ALTER TABLE `departments`
  ADD PRIMARY KEY (`DepartmentId`),
  ADD UNIQUE KEY `DepartmentName` (`DepartmentName`);

--
-- Indexes for table `enrollments`
--
ALTER TABLE `enrollments`
  ADD PRIMARY KEY (`EnrollmentId`),
  ADD UNIQUE KEY `UQ_Enr` (`StudentId`,`CourseId`),
  ADD KEY `FK_Enr_Courses` (`CourseId`),
  ADD KEY `FK_Enr_Semesters` (`SemesterId`);

--
-- Indexes for table `semesters`
--
ALTER TABLE `semesters`
  ADD PRIMARY KEY (`SemesterId`),
  ADD UNIQUE KEY `SemesterName` (`SemesterName`);

--
-- Indexes for table `students`
--
ALTER TABLE `students`
  ADD PRIMARY KEY (`StudentId`),
  ADD UNIQUE KEY `UQ_Students_Email` (`Email`),
  ADD KEY `FK_Students_Departments` (`DepartmentId`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`UserId`),
  ADD UNIQUE KEY `Username` (`Username`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `auditlog`
--
ALTER TABLE `auditlog`
  MODIFY `LogId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `courses`
--
ALTER TABLE `courses`
  MODIFY `CourseId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=10;

--
-- AUTO_INCREMENT for table `departments`
--
ALTER TABLE `departments`
  MODIFY `DepartmentId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `enrollments`
--
ALTER TABLE `enrollments`
  MODIFY `EnrollmentId` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `semesters`
--
ALTER TABLE `semesters`
  MODIFY `SemesterId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT for table `students`
--
ALTER TABLE `students`
  MODIFY `StudentId` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `UserId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `auditlog`
--
ALTER TABLE `auditlog`
  ADD CONSTRAINT `FK_Audit_Users` FOREIGN KEY (`UserId`) REFERENCES `users` (`UserId`) ON DELETE SET NULL;

--
-- Constraints for table `enrollments`
--
ALTER TABLE `enrollments`
  ADD CONSTRAINT `FK_Enr_Courses` FOREIGN KEY (`CourseId`) REFERENCES `courses` (`CourseId`),
  ADD CONSTRAINT `FK_Enr_Semesters` FOREIGN KEY (`SemesterId`) REFERENCES `semesters` (`SemesterId`),
  ADD CONSTRAINT `FK_Enr_Students` FOREIGN KEY (`StudentId`) REFERENCES `students` (`StudentId`) ON DELETE CASCADE;

--
-- Constraints for table `students`
--
ALTER TABLE `students`
  ADD CONSTRAINT `FK_Students_Departments` FOREIGN KEY (`DepartmentId`) REFERENCES `departments` (`DepartmentId`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
