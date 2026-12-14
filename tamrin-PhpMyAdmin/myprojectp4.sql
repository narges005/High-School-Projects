-- phpMyAdmin SQL Dump
-- version 5.1.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1:3306
-- Generation Time: Mar 30, 2024 at 08:04 AM
-- Server version: 5.7.36
-- PHP Version: 7.4.26

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `myprojectp4`
--

-- --------------------------------------------------------

--
-- Table structure for table `kharid`
--

DROP TABLE IF EXISTS `kharid`;
CREATE TABLE IF NOT EXISTS `kharid` (
  `kharid_id` varchar(4) COLLATE utf8_persian_ci NOT NULL,
  `r_id` varchar(4) COLLATE utf8_persian_ci NOT NULL,
  `hazine` int(11) NOT NULL,
  PRIMARY KEY (`kharid_id`)
) ENGINE=MyISAM DEFAULT CHARSET=utf8 COLLATE=utf8_persian_ci;

--
-- Dumping data for table `kharid`
--

INSERT INTO `kharid` (`kharid_id`, `r_id`, `hazine`) VALUES
('7000', '5000', 200000),
('7001', '5001', 30000),
('7003', '5002', 50000);

-- --------------------------------------------------------

--
-- Table structure for table `khodro`
--

DROP TABLE IF EXISTS `khodro`;
CREATE TABLE IF NOT EXISTS `khodro` (
  `malek_id` varchar(4) COLLATE utf8_persian_ci NOT NULL,
  `malek_name` varchar(30) COLLATE utf8_persian_ci NOT NULL,
  `kh_name` varchar(20) COLLATE utf8_persian_ci NOT NULL,
  `kh_id` varchar(4) COLLATE utf8_persian_ci NOT NULL,
  `kh_type` varchar(10) COLLATE utf8_persian_ci NOT NULL,
  `kh_pelock` varchar(10) COLLATE utf8_persian_ci NOT NULL,
  PRIMARY KEY (`kh_id`)
) ENGINE=MyISAM DEFAULT CHARSET=utf8 COLLATE=utf8_persian_ci;

--
-- Dumping data for table `khodro`
--

INSERT INTO `khodro` (`malek_id`, `malek_name`, `kh_name`, `kh_id`, `kh_type`, `kh_pelock`) VALUES
('200', 'احمد حسنی', 'پژو', '1', 'دوگانه سوز', '977'),
('201', 'علی ولیپور', 'پیکان', '2', 'کاربراتور', '222'),
('202', 'حسین دهقان', 'کارا', '3', 'بنزینی', '2543'),
('201', 'روح الله', 'رواسال', '4', 'هیپرید', '627');

-- --------------------------------------------------------

--
-- Table structure for table `micanic`
--

DROP TABLE IF EXISTS `micanic`;
CREATE TABLE IF NOT EXISTS `micanic` (
  `mic_id` varchar(4) COLLATE utf8_persian_ci NOT NULL,
  `mic_name` varchar(30) COLLATE utf8_persian_ci NOT NULL,
  PRIMARY KEY (`mic_id`)
) ENGINE=MyISAM DEFAULT CHARSET=utf8 COLLATE=utf8_persian_ci;

--
-- Dumping data for table `micanic`
--

INSERT INTO `micanic` (`mic_id`, `mic_name`) VALUES
('1000', 'امین محمد پور'),
('1001', 'یاسر جلیلی '),
('1002', 'احمد مکانیک');

-- --------------------------------------------------------

--
-- Table structure for table `repair`
--

DROP TABLE IF EXISTS `repair`;
CREATE TABLE IF NOT EXISTS `repair` (
  `r_id` varchar(4) COLLATE utf8_persian_ci NOT NULL,
  `type_id` varchar(4) COLLATE utf8_persian_ci NOT NULL,
  `kh_id` varchar(4) COLLATE utf8_persian_ci NOT NULL,
  `seg_id` varchar(4) COLLATE utf8_persian_ci NOT NULL,
  `mic_id` varchar(4) COLLATE utf8_persian_ci NOT NULL,
  PRIMARY KEY (`r_id`)
) ENGINE=MyISAM DEFAULT CHARSET=utf8 COLLATE=utf8_persian_ci;

--
-- Dumping data for table `repair`
--

INSERT INTO `repair` (`r_id`, `type_id`, `kh_id`, `seg_id`, `mic_id`) VALUES
('5000', '500', '1', '100', '1000'),
('5001', '501', '2', '101', '1000'),
('5002', '502', '3', '102', '1001'),
('5004', '500', '4', '100', '1002'),
('5003', '502', '5', '102', '1000');

-- --------------------------------------------------------

--
-- Table structure for table `segment`
--

DROP TABLE IF EXISTS `segment`;
CREATE TABLE IF NOT EXISTS `segment` (
  `seg_id` varchar(4) COLLATE utf8_persian_ci NOT NULL,
  `seg_name` varchar(30) COLLATE utf8_persian_ci NOT NULL,
  `seg_price` int(11) NOT NULL,
  PRIMARY KEY (`seg_id`)
) ENGINE=MyISAM DEFAULT CHARSET=utf8 COLLATE=utf8_persian_ci;

--
-- Dumping data for table `segment`
--

INSERT INTO `segment` (`seg_id`, `seg_name`, `seg_price`) VALUES
('100', 'ترمز', 50000),
('101', 'صفحه دیسک', 100000),
('102', 'کمک فنر', 80000);

-- --------------------------------------------------------

--
-- Table structure for table `type_ripaer`
--

DROP TABLE IF EXISTS `type_ripaer`;
CREATE TABLE IF NOT EXISTS `type_ripaer` (
  `type_id` varchar(4) COLLATE utf8_persian_ci NOT NULL,
  `type_name` varchar(20) COLLATE utf8_persian_ci NOT NULL,
  `type_price` int(11) NOT NULL,
  PRIMARY KEY (`type_id`)
) ENGINE=MyISAM DEFAULT CHARSET=utf8 COLLATE=utf8_persian_ci;

--
-- Dumping data for table `type_ripaer`
--

INSERT INTO `type_ripaer` (`type_id`, `type_name`, `type_price`) VALUES
('500', 'تعویض', 6000),
('501', 'جزئی', 90000),
('502', 'کلی', 100000);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
