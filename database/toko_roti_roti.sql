-- MariaDB dump 10.19  Distrib 10.4.32-MariaDB, for Win64 (AMD64)
--
-- Host: localhost    Database: toko_roti_roti
-- ------------------------------------------------------
-- Server version	10.4.32-MariaDB-log

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Current Database: `toko_roti_roti`
--

CREATE DATABASE /*!32312 IF NOT EXISTS*/ `toko_roti_roti` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci */;

USE `toko_roti_roti`;

--
-- Table structure for table `bundle`
--

DROP TABLE IF EXISTS `bundle`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `bundle` (
  `id_bundle` int(11) NOT NULL AUTO_INCREMENT,
  `nama_bundle` varchar(100) NOT NULL,
  PRIMARY KEY (`id_bundle`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `bundle`
--

LOCK TABLES `bundle` WRITE;
/*!40000 ALTER TABLE `bundle` DISABLE KEYS */;
INSERT INTO `bundle` VALUES (1,'Snack Box Ekonomis (3 Item)'),(2,'Snack Box Rapat (4 Item)'),(3,'Snack Box Spesial (4 Item)');
/*!40000 ALTER TABLE `bundle` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `detail_bundle`
--

DROP TABLE IF EXISTS `detail_bundle`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `detail_bundle` (
  `id_detail_bundle` int(11) NOT NULL AUTO_INCREMENT,
  `id_bundle` int(11) NOT NULL,
  `id_produk` int(11) NOT NULL,
  `qty` int(11) NOT NULL,
  PRIMARY KEY (`id_detail_bundle`),
  KEY `id_bundle` (`id_bundle`),
  KEY `id_produk` (`id_produk`),
  CONSTRAINT `detail_bundle_ibfk_1` FOREIGN KEY (`id_bundle`) REFERENCES `bundle` (`id_bundle`) ON DELETE CASCADE,
  CONSTRAINT `detail_bundle_ibfk_2` FOREIGN KEY (`id_produk`) REFERENCES `produk` (`id_produk`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `detail_bundle`
--

LOCK TABLES `detail_bundle` WRITE;
/*!40000 ALTER TABLE `detail_bundle` DISABLE KEYS */;
INSERT INTO `detail_bundle` VALUES (1,1,2,1),(2,1,8,1),(3,1,33,1),(4,2,37,1),(5,2,34,1),(6,2,16,1),(7,2,29,1),(8,3,35,1),(9,3,30,1),(10,3,19,1),(11,3,23,1);
/*!40000 ALTER TABLE `detail_bundle` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `detail_pesanan`
--

DROP TABLE IF EXISTS `detail_pesanan`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `detail_pesanan` (
  `id_detail` int(11) NOT NULL AUTO_INCREMENT,
  `id_pesanan` int(11) NOT NULL,
  `id_produk` int(11) DEFAULT NULL,
  `id_bundle` int(11) DEFAULT NULL,
  `qty` int(11) NOT NULL DEFAULT 1,
  `subtotal` decimal(12,2) NOT NULL,
  `harga_satuan` decimal(12,2) NOT NULL,
  `catatan` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`id_detail`),
  KEY `fk_detail_pesanan` (`id_pesanan`),
  KEY `fk_detail_produk` (`id_produk`),
  CONSTRAINT `fk_detail_pesanan` FOREIGN KEY (`id_pesanan`) REFERENCES `pesanan` (`id_pesanan`),
  CONSTRAINT `fk_detail_produk` FOREIGN KEY (`id_produk`) REFERENCES `produk` (`id_produk`)
) ENGINE=InnoDB AUTO_INCREMENT=41 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `detail_pesanan`
--

LOCK TABLES `detail_pesanan` WRITE;
/*!40000 ALTER TABLE `detail_pesanan` DISABLE KEYS */;
INSERT INTO `detail_pesanan` VALUES (1,1,1,NULL,10,20000.00,2000.00,NULL),(2,2,34,NULL,20,100000.00,5000.00,'Tanpa cabe'),(3,2,13,NULL,15,60000.00,4000.00,NULL),(4,2,9,NULL,6,30000.00,5000.00,NULL),(5,3,37,NULL,30,150000.00,5000.00,NULL),(6,3,16,NULL,20,90000.00,4500.00,NULL),(7,3,19,NULL,20,90000.00,4500.00,NULL),(8,4,2,NULL,15,60000.00,4000.00,NULL),(9,4,35,NULL,15,75000.00,5000.00,NULL),(10,5,30,NULL,25,125000.00,5000.00,NULL),(11,5,25,NULL,20,120000.00,6000.00,NULL),(12,5,8,NULL,20,80000.00,4000.00,NULL),(13,6,33,NULL,15,75000.00,5000.00,NULL),(14,6,3,NULL,20,80000.00,4000.00,NULL),(15,7,36,NULL,10,50000.00,5000.00,NULL),(16,7,29,NULL,10,45000.00,4500.00,NULL),(17,7,6,NULL,10,40000.00,4000.00,NULL),(18,8,34,NULL,20,100000.00,5000.00,'Tanpa cabe'),(19,8,13,NULL,15,60000.00,4000.00,NULL),(20,8,9,NULL,6,30000.00,5000.00,NULL),(21,9,37,NULL,30,150000.00,5000.00,NULL),(22,9,16,NULL,20,90000.00,4500.00,NULL),(23,9,19,NULL,20,90000.00,4500.00,NULL),(24,10,2,NULL,15,60000.00,4000.00,NULL),(25,10,35,NULL,15,75000.00,5000.00,NULL),(26,11,30,NULL,25,125000.00,5000.00,NULL),(27,11,25,NULL,20,120000.00,6000.00,NULL),(28,11,8,NULL,20,80000.00,4000.00,NULL),(29,12,33,NULL,15,75000.00,5000.00,NULL),(30,12,3,NULL,20,80000.00,4000.00,NULL),(31,13,36,NULL,10,50000.00,5000.00,NULL),(32,13,29,NULL,10,45000.00,4500.00,NULL),(33,13,6,NULL,10,40000.00,4000.00,NULL),(34,14,2,NULL,1,4000.00,4000.00,'Paket: Snack Box Ekonomis (3 Item)'),(35,14,8,NULL,1,4000.00,4000.00,'Paket: Snack Box Ekonomis (3 Item)'),(36,14,33,NULL,1,5000.00,5000.00,'Paket: Snack Box Ekonomis (3 Item)'),(37,15,35,NULL,1,5000.00,5000.00,'Paket: Snack Box Spesial (4 Item)'),(38,15,30,NULL,1,5000.00,5000.00,'Paket: Snack Box Spesial (4 Item)'),(39,15,19,NULL,1,4500.00,4500.00,'Paket: Snack Box Spesial (4 Item)'),(40,15,23,NULL,1,4500.00,4500.00,'Paket: Snack Box Spesial (4 Item)');
/*!40000 ALTER TABLE `detail_pesanan` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `karyawan`
--

DROP TABLE IF EXISTS `karyawan`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `karyawan` (
  `id_karyawan` int(11) NOT NULL AUTO_INCREMENT,
  `nama` varchar(100) NOT NULL,
  `role` enum('Owner','Kasir') NOT NULL,
  PRIMARY KEY (`id_karyawan`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `karyawan`
--

LOCK TABLES `karyawan` WRITE;
/*!40000 ALTER TABLE `karyawan` DISABLE KEYS */;
INSERT INTO `karyawan` VALUES (1,'owner_toko_roti','Owner'),(2,'kasir','Kasir');
/*!40000 ALTER TABLE `karyawan` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `pelanggan`
--

DROP TABLE IF EXISTS `pelanggan`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `pelanggan` (
  `id_pelanggan` int(11) NOT NULL AUTO_INCREMENT,
  `nama` varchar(100) NOT NULL,
  `kontak` varchar(30) DEFAULT NULL,
  `alamat` text DEFAULT NULL,
  `tipe` varchar(20) NOT NULL DEFAULT 'individu',
  `alamat_pengiriman` varchar(255) DEFAULT NULL,
  `email` varchar(100) DEFAULT NULL,
  `no_hp` varchar(20) DEFAULT NULL,
  `termin_hari` int(11) NOT NULL DEFAULT 0,
  `is_deleted` tinyint(1) NOT NULL DEFAULT 0,
  PRIMARY KEY (`id_pelanggan`)
) ENGINE=InnoDB AUTO_INCREMENT=19 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `pelanggan`
--

LOCK TABLES `pelanggan` WRITE;
/*!40000 ALTER TABLE `pelanggan` DISABLE KEYS */;
INSERT INTO `pelanggan` VALUES (1,'Ahmad','08888888',NULL,'individu',NULL,NULL,'08888888',0,0),(2,'Abid',NULL,NULL,'individu','UPN','AbidSatya@gmail.com','0812345678',0,0),(3,'Rina Kusuma',NULL,NULL,'individu','Jl. Karah Indah No. 12, Surabaya','rina.kusuma@gmail.com','081234560001',0,0),(4,'Hendra Wijaya',NULL,NULL,'individu','Jl. Ketintang Baru III No. 8, Surabaya','hendra.w@yahoo.com','081355660002',0,0),(5,'Ibu Sari Dewi',NULL,NULL,'reseller','Jl. Jambangan Kebon Agung 45, Surabaya','sari.snack@gmail.com','085677880003',7,0),(6,'CV Berkah Catering',NULL,NULL,'perusahaan','Jl. Ahmad Yani No. 120, Surabaya','order@berkahcatering.co.id','031-8291122',14,0),(7,'Dian Pratama',NULL,NULL,'individu','Jl. Pagesangan II No. 19, Surabaya','dian.pratama@gmail.com','082199000004',0,0),(8,'Koperasi UPN Jaya',NULL,NULL,'perusahaan','Jl. Rungkut Madya No. 1, Surabaya','koperasi@upnjaya.ac.id','031-8706369',30,0),(9,'Nadia Putri',NULL,NULL,'reseller','Jl. Gayungan PTT No. 5, Surabaya','nadia.putri@gmail.com','087811220005',7,0),(10,'Bapak Joko Susilo',NULL,NULL,'individu','Jl. Wonokromo Tengah 27, Surabaya',NULL,'085233440006',0,0);
/*!40000 ALTER TABLE `pelanggan` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `pembayaran`
--

DROP TABLE IF EXISTS `pembayaran`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `pembayaran` (
  `id_bayar` int(11) NOT NULL AUTO_INCREMENT,
  `id_pesanan` int(11) NOT NULL,
  `id_karyawan` int(11) DEFAULT NULL,
  `tgl_bayar` date NOT NULL,
  `jumlah` decimal(12,2) NOT NULL,
  `metode` varchar(15) NOT NULL DEFAULT 'transfer',
  `jenis` varchar(15) NOT NULL DEFAULT 'DP',
  PRIMARY KEY (`id_bayar`),
  KEY `fk_pembayaran_pesanan` (`id_pesanan`),
  CONSTRAINT `fk_pembayaran_pesanan` FOREIGN KEY (`id_pesanan`) REFERENCES `pesanan` (`id_pesanan`)
) ENGINE=InnoDB AUTO_INCREMENT=14 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `pembayaran`
--

LOCK TABLES `pembayaran` WRITE;
/*!40000 ALTER TABLE `pembayaran` DISABLE KEYS */;
INSERT INTO `pembayaran` VALUES (1,1,1,'2026-12-13',20000.00,'transfer','LUNAS'),(2,2,2,'2026-12-09',190000.00,'transfer','LUNAS'),(3,3,2,'2026-12-10',150000.00,'transfer','DP'),(4,4,1,'2026-12-11',135000.00,'cash','LUNAS'),(5,5,2,'2026-12-12',150000.00,'QRIS','DP'),(6,6,2,'2026-12-13',155000.00,'QRIS','LUNAS'),(7,8,2,'2026-12-09',190000.00,'transfer','LUNAS'),(8,9,2,'2026-12-10',150000.00,'transfer','DP'),(9,10,1,'2026-12-11',135000.00,'cash','LUNAS'),(10,11,2,'2026-12-12',150000.00,'QRIS','DP'),(11,12,2,'2026-12-13',155000.00,'QRIS','LUNAS'),(12,14,2,'2026-12-14',13000.00,'transfer','LUNAS'),(13,15,2,'2026-12-14',19000.00,'transfer','LUNAS');
/*!40000 ALTER TABLE `pembayaran` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `pesanan`
--

DROP TABLE IF EXISTS `pesanan`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `pesanan` (
  `id_pesanan` int(11) NOT NULL AUTO_INCREMENT,
  `id_pelanggan` int(11) NOT NULL,
  `id_karyawan` int(11) DEFAULT NULL,
  `alamat_pengiriman` varchar(255) DEFAULT NULL,
  `tgl_pesan` date NOT NULL,
  `tgl_kirim` date DEFAULT NULL,
  `total` decimal(12,2) NOT NULL DEFAULT 0.00,
  `dp` decimal(12,2) NOT NULL DEFAULT 0.00,
  `sisa` decimal(12,2) NOT NULL DEFAULT 0.00,
  `jam_kirim` time DEFAULT NULL,
  `sumber` varchar(20) NOT NULL DEFAULT 'WA',
  `status_pesanan` varchar(20) NOT NULL DEFAULT 'BARU',
  `status_bayar` varchar(15) NOT NULL DEFAULT 'BELUM',
  `catatan` text DEFAULT NULL,
  PRIMARY KEY (`id_pesanan`),
  KEY `fk_pesanan_pelanggan` (`id_pelanggan`),
  CONSTRAINT `fk_pesanan_pelanggan` FOREIGN KEY (`id_pelanggan`) REFERENCES `pelanggan` (`id_pelanggan`)
) ENGINE=InnoDB AUTO_INCREMENT=16 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `pesanan`
--

LOCK TABLES `pesanan` WRITE;
/*!40000 ALTER TABLE `pesanan` DISABLE KEYS */;
INSERT INTO `pesanan` VALUES (1,2,1,'UPN','2026-12-13',NULL,20000.00,20000.00,0.00,NULL,'WA','SELESAI','LUNAS',NULL),(2,3,2,'Jl. Karah Indah No. 12, Surabaya','2026-12-09','2026-12-10',190000.00,190000.00,0.00,'07:30:00','WA','SELESAI','LUNAS','Kotak snack pengajian'),(3,6,2,'Jl. Ahmad Yani No. 120, Surabaya','2026-12-10','2026-12-11',330000.00,150000.00,180000.00,'08:00:00','Telepon','SELESAI','DP','Acara rapat kantor'),(4,5,1,'Jl. Jambangan Kebon Agung 45, Surabaya','2026-12-11','2026-12-11',135000.00,135000.00,0.00,'14:00:00','Langsung','SELESAI','LUNAS','Ambil langsung di toko'),(5,8,2,'Jl. Rungkut Madya No. 1, Surabaya','2026-12-12','2026-12-14',325000.00,150000.00,175000.00,'09:00:00','WA','DIPROSES','DP','Seminar fakultas'),(6,7,2,'Jl. Pagesangan II No. 19, Surabaya','2026-12-13','2026-12-13',155000.00,155000.00,0.00,'16:00:00','WA','DIPROSES','LUNAS','Snack arisan sore'),(7,9,2,'Jl. Gayungan PTT No. 5, Surabaya','2026-12-13','2026-12-15',135000.00,0.00,135000.00,'10:00:00','WA','BARU','BELUM','Bayar saat ambil'),(8,3,2,'Jl. Karah Indah No. 12, Surabaya','2026-12-09','2026-12-10',190000.00,190000.00,0.00,'07:30:00','WA','SELESAI','LUNAS','Kotak snack pengajian'),(9,6,2,'Jl. Ahmad Yani No. 120, Surabaya','2026-12-10','2026-12-11',330000.00,150000.00,180000.00,'08:00:00','Telepon','SELESAI','DP','Acara rapat kantor'),(10,5,1,'Jl. Jambangan Kebon Agung 45, Surabaya','2026-12-11','2026-12-11',135000.00,135000.00,0.00,'14:00:00','Langsung','SELESAI','LUNAS','Ambil langsung di toko'),(11,8,2,'Jl. Rungkut Madya No. 1, Surabaya','2026-12-12','2026-12-14',325000.00,150000.00,175000.00,'09:00:00','WA','DIPROSES','DP','Seminar fakultas'),(12,7,2,'Jl. Pagesangan II No. 19, Surabaya','2026-12-13','2026-12-13',155000.00,155000.00,0.00,'16:00:00','WA','DIPROSES','LUNAS','Snack arisan sore'),(13,9,2,'Jl. Gayungan PTT No. 5, Surabaya','2026-12-13','2026-12-15',135000.00,0.00,135000.00,'10:00:00','WA','BARU','BELUM','Bayar saat ambil'),(14,2,2,'JL RUNGKUT ASRI','2026-12-14','2026-12-16',13000.00,13000.00,0.00,NULL,'WA','BARU','LUNAS','Paket: Snack Box Ekonomis (3 Item) (1 box)'),(15,1,2,'jalan ampel denta','2026-12-14','2026-12-15',19000.00,19000.00,0.00,'15:20:14','WA','BARU','LUNAS','Paket: Snack Box Spesial (4 Item) (1 box)');
/*!40000 ALTER TABLE `pesanan` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `produk`
--

DROP TABLE IF EXISTS `produk`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `produk` (
  `id_produk` int(11) NOT NULL AUTO_INCREMENT,
  `nama_produk` varchar(100) NOT NULL,
  `harga_jual` decimal(12,2) NOT NULL DEFAULT 0.00,
  `deskripsi` varchar(255) DEFAULT NULL,
  `kategori` varchar(30) NOT NULL DEFAULT 'Roti',
  `hpp` decimal(12,2) NOT NULL DEFAULT 0.00,
  `masa_simpan_jam` int(11) DEFAULT NULL,
  PRIMARY KEY (`id_produk`),
  CONSTRAINT `chk_produk_kategori` CHECK (`kategori` in ('Kue','Roti','Jajan Basah','Jajan Kering'))
) ENGINE=InnoDB AUTO_INCREMENT=74 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `produk`
--

LOCK TABLES `produk` WRITE;
/*!40000 ALTER TABLE `produk` DISABLE KEYS */;
INSERT INTO `produk` VALUES (1,'Donat',2000.00,NULL,'Roti',1500.00,5),(2,'Dadar gulung',4000.00,NULL,'Jajan Basah',2500.00,24),(3,'Dadar gulung mawar',4000.00,NULL,'Jajan Basah',2500.00,24),(4,'Dadar gulung cklt pisang',4000.00,NULL,'Jajan Basah',2500.00,24),(5,'Lapis beras bunga',4000.00,NULL,'Jajan Basah',2500.00,24),(6,'Talam manis (pandan)',4000.00,NULL,'Jajan Basah',2500.00,24),(7,'Talam ebi',4000.00,NULL,'Jajan Basah',2500.00,24),(8,'Putu ayu',4000.00,NULL,'Jajan Basah',2500.00,24),(9,'Lumpur surga',5000.00,NULL,'Jajan Basah',3000.00,24),(10,'Lanun ireng, ijo',4000.00,NULL,'Jajan Basah',2500.00,24),(11,'Awuk Awuk/iwel2',4000.00,NULL,'Jajan Basah',2500.00,24),(12,'Putri mandi',4000.00,NULL,'Jajan Basah',2500.00,24),(13,'Klepon',4000.00,NULL,'Jajan Basah',2500.00,12),(14,'Nagasari',4000.00,NULL,'Jajan Basah',2500.00,24),(15,'Bolu sakura',4000.00,NULL,'Kue',2500.00,48),(16,'Brownies kukus',4500.00,NULL,'Kue',2700.00,72),(17,'Bolu kukus',4000.00,NULL,'Kue',2500.00,48),(18,'Nona manis',4000.00,NULL,'Jajan Basah',2500.00,24),(19,'Pukis',4500.00,NULL,'Jajan Basah',2700.00,24),(20,'Ketan srikaya',4500.00,NULL,'Jajan Basah',2700.00,24),(21,'Cantik manis',4000.00,NULL,'Jajan Basah',2500.00,24),(22,'Mata roda',4000.00,NULL,'Jajan Basah',2500.00,24),(23,'Bika ambon',4500.00,NULL,'Kue',2700.00,48),(24,'Bongko pisang',4000.00,NULL,'Jajan Basah',2500.00,24),(25,'Bongko daging',6000.00,NULL,'Jajan Basah',3500.00,24),(26,'Apem selong',4000.00,NULL,'Jajan Basah',2500.00,24),(27,'Surabi',4500.00,NULL,'Jajan Basah',2700.00,24),(28,'Lumpur kentang',4500.00,NULL,'Jajan Basah',2700.00,24),(29,'Onde onde',4500.00,NULL,'Jajan Basah',2700.00,24),(30,'Klapert tart',5000.00,NULL,'Kue',3000.00,48),(31,'Lapis pelangi',4500.00,NULL,'Kue',2700.00,48),(32,'Keroket kentang',5000.00,NULL,'Jajan Basah',3000.00,24),(33,'Risoles roghut',5000.00,NULL,'Jajan Basah',3000.00,24),(34,'Risoles mayo',5000.00,NULL,'Jajan Basah',3000.00,24),(35,'Sosis solo',5000.00,NULL,'Jajan Basah',3000.00,24),(36,'Lemper bakar',5000.00,NULL,'Jajan Basah',3000.00,24),(37,'Lemper ayam',5000.00,NULL,'Jajan Basah',3000.00,24);
/*!40000 ALTER TABLE `produk` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Temporary table structure for view `v_nota`
--

DROP TABLE IF EXISTS `v_nota`;
/*!50001 DROP VIEW IF EXISTS `v_nota`*/;
SET @saved_cs_client     = @@character_set_client;
SET character_set_client = utf8;
/*!50001 CREATE VIEW `v_nota` AS SELECT
 1 AS `id_pesanan`,
  1 AS `tgl_pesan`,
  1 AS `nama`,
  1 AS `nama_produk`,
  1 AS `qty`,
  1 AS `harga_satuan`,
  1 AS `subtotal` */;
SET character_set_client = @saved_cs_client;

--
-- Temporary table structure for view `v_nota_transaksi`
--

DROP TABLE IF EXISTS `v_nota_transaksi`;
/*!50001 DROP VIEW IF EXISTS `v_nota_transaksi`*/;
SET @saved_cs_client     = @@character_set_client;
SET character_set_client = utf8;
/*!50001 CREATE VIEW `v_nota_transaksi` AS SELECT
 1 AS `id_pesanan`,
  1 AS `tgl_pesan`,
  1 AS `tgl_kirim`,
  1 AS `jam_kirim`,
  1 AS `nama_pelanggan`,
  1 AS `tipe_pelanggan`,
  1 AS `nama_produk`,
  1 AS `qty`,
  1 AS `harga_satuan`,
  1 AS `subtotal`,
  1 AS `total`,
  1 AS `dp`,
  1 AS `sisa`,
  1 AS `status_pesanan`,
  1 AS `status_bayar`,
  1 AS `catatan` */;
SET character_set_client = @saved_cs_client;

--
-- Dumping routines for database 'toko_roti_roti'
--

--
-- Current Database: `toko_roti_roti`
--

USE `toko_roti_roti`;

--
-- Final view structure for view `v_nota`
--

/*!50001 DROP VIEW IF EXISTS `v_nota`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_unicode_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `v_nota` AS select `ps`.`id_pesanan` AS `id_pesanan`,`ps`.`tgl_pesan` AS `tgl_pesan`,`pl`.`nama` AS `nama`,`pr`.`nama_produk` AS `nama_produk`,`dp`.`qty` AS `qty`,`dp`.`harga_satuan` AS `harga_satuan`,`dp`.`subtotal` AS `subtotal` from (((`pesanan` `ps` join `pelanggan` `pl` on(`ps`.`id_pelanggan` = `pl`.`id_pelanggan`)) join `detail_pesanan` `dp` on(`ps`.`id_pesanan` = `dp`.`id_pesanan`)) join `produk` `pr` on(`dp`.`id_produk` = `pr`.`id_produk`)) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `v_nota_transaksi`
--

/*!50001 DROP VIEW IF EXISTS `v_nota_transaksi`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = cp850 */;
/*!50001 SET character_set_results     = cp850 */;
/*!50001 SET collation_connection      = cp850_general_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `v_nota_transaksi` AS select `p`.`id_pesanan` AS `id_pesanan`,`p`.`tgl_pesan` AS `tgl_pesan`,`p`.`tgl_kirim` AS `tgl_kirim`,`p`.`jam_kirim` AS `jam_kirim`,`pl`.`nama` AS `nama_pelanggan`,`pl`.`tipe` AS `tipe_pelanggan`,`pr`.`nama_produk` AS `nama_produk`,`d`.`qty` AS `qty`,`d`.`harga_satuan` AS `harga_satuan`,`d`.`subtotal` AS `subtotal`,`p`.`total` AS `total`,`p`.`dp` AS `dp`,`p`.`sisa` AS `sisa`,`p`.`status_pesanan` AS `status_pesanan`,`p`.`status_bayar` AS `status_bayar`,`p`.`catatan` AS `catatan` from (((`pesanan` `p` join `pelanggan` `pl` on(`p`.`id_pelanggan` = `pl`.`id_pelanggan`)) join `detail_pesanan` `d` on(`p`.`id_pesanan` = `d`.`id_pesanan`)) join `produk` `pr` on(`d`.`id_produk` = `pr`.`id_produk`)) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-14 23:27:19
