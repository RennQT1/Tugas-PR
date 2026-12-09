-- =====================================================
-- MIGRASI untuk database yang SUDAH berjalan (Fase 2):
--   tabel mata_kuliah  ->  master_mata_kuliah (+ kolom prodi_id)
--   tabel baru: master_fakultas, master_prodi
-- Jalankan sekali di database sistem_akademik. Data lama tetap aman.
-- Mata kuliah yang sudah ada otomatis dikaitkan ke prodi 'IF'
-- (ubah lewat halaman Edit setelahnya bila perlu).
-- Aman dijalankan berulang.
-- =====================================================

CREATE TABLE IF NOT EXISTS master_fakultas (
    id    INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    kode  VARCHAR(10)  NOT NULL UNIQUE,
    nama  VARCHAR(100) NOT NULL
);

CREATE TABLE IF NOT EXISTS master_prodi (
    id           INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    kode         VARCHAR(10)  NOT NULL UNIQUE,
    nama         VARCHAR(100) NOT NULL,
    jenjang      VARCHAR(10)  NOT NULL,
    fakultas_id  INTEGER      NOT NULL REFERENCES master_fakultas(id) ON DELETE RESTRICT
);

INSERT INTO master_fakultas (kode, nama) VALUES
    ('FTI', 'Fakultas Teknologi Industri'),
    ('FEB', 'Fakultas Ekonomi dan Bisnis')
ON CONFLICT (kode) DO NOTHING;

INSERT INTO master_prodi (kode, nama, jenjang, fakultas_id)
SELECT v.kode, v.nama, v.jenjang, f.id
FROM (VALUES
    ('IF', 'Teknik Informatika', 'S1', 'FTI'),
    ('SI', 'Sistem Informasi',   'S1', 'FTI'),
    ('MJ', 'Manajemen',          'S1', 'FEB')
) AS v(kode, nama, jenjang, fk)
JOIN master_fakultas f ON f.kode = v.fk
ON CONFLICT (kode) DO NOTHING;

-- Ganti nama tabel lama (hanya jika masih bernama mata_kuliah)
DO $$
BEGIN
    IF to_regclass('public.mata_kuliah') IS NOT NULL
       AND to_regclass('public.master_mata_kuliah') IS NULL THEN
        ALTER TABLE mata_kuliah RENAME TO master_mata_kuliah;
    END IF;
END $$;

-- Instalasi tanpa tabel lama: buat langsung dengan struktur baru
CREATE TABLE IF NOT EXISTS master_mata_kuliah (
    id        INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    kode      VARCHAR(10)  NOT NULL UNIQUE,
    nama      VARCHAR(100) NOT NULL,
    sks       INTEGER      NOT NULL CHECK (sks BETWEEN 1 AND 6),
    prodi_id  INTEGER      NOT NULL REFERENCES master_prodi(id) ON DELETE RESTRICT
);

-- Tabel hasil rename belum punya kolom prodi_id
ALTER TABLE master_mata_kuliah
    ADD COLUMN IF NOT EXISTS prodi_id INTEGER REFERENCES master_prodi(id) ON DELETE RESTRICT;

UPDATE master_mata_kuliah
SET prodi_id = (SELECT id FROM master_prodi WHERE kode = 'IF')
WHERE prodi_id IS NULL;

ALTER TABLE master_mata_kuliah ALTER COLUMN prodi_id SET NOT NULL;

select * from dosen
