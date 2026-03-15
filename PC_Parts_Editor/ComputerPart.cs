namespace PC_Parts_Editor
{
    // БАЗОВЫЙ КЛАСС
    public class ComputerPart
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Brand { get; set; }
        //public int Price { get; set; }
        public string Category { get; set; } // Для фильтрации
    }

    // 1. ПРОЦЕССОР (CPU)
    public class CpuPart : ComputerPart
    {
        public string Socket { get; set; }    // Совместимость с матплатой (AM4, LGA1700)
        public int Cores { get; set; }         // Ядра
        public double Frequency { get; set; }  // Частота ГГц
        public int TDP { get; set; }           // Тепловыделение (нужно для выбора кулера)
    }

    // 2. ВИДЕОКАРТА (GPU)
    public class GpuPart : ComputerPart
    {
        public int VramGb { get; set; }        // Объем памяти
        public int LengthMm { get; set; }      // Длина в мм (чтобы влезла в корпус)
        public int RecommendedPSU { get; set; } // Рекомендуемый БП (Вт)
    }

    // 3. МАТЕРИНСКАЯ ПЛАТА (Motherboard)
    public class MotherboardPart : ComputerPart
    {
        public string Socket { get; set; }     // Должен совпадать с CPU
        public string FormFactor { get; set; } // ATX, mATX, ITX (совместимость с корпусом)
        public string RamType { get; set; }    // DDR4 или DDR5
    }

    // 4. ОПЕРАТИВНАЯ ПАМЯТЬ (RAM)
    public class RamPart : ComputerPart
    {
        public int CapacityGb { get; set; }    // Объем
        public string RamType { get; set; }    // DDR4 или DDR5
        public int FrequencyMHz { get; set; }  // Частота
    }

    // 5. НАКОПИТЕЛЬ (Storage - SSD/HDD)
    public class StoragePart : ComputerPart
    {
        public int CapacityGb { get; set; }    // Объем
        public string Type { get; set; }       // SSD, HDD, NVMe
        public int ReadSpeed { get; set; }     // Скорость чтения (для рейтинга ПК)
    }

    // 6. БЛОК ПИТАНИЯ (PSU)
    public class PsuPart : ComputerPart
    {
        public int Wattage { get; set; }       // Мощность Вт
        public string Efficiency { get; set; } // 80 Plus Gold, Bronze и т.д.
    }

    // 7. КОРПУС (Case)
    public class CasePart : ComputerPart
    {
        public string MaxFormFactor { get; set; } // Какой макс. размер плат влезет
        public int MaxGpuLength { get; set; }     // Макс. длина видеокарты
    }

    // 8. ОХЛАЖДЕНИЕ (Cooler)
    public class CoolerPart : ComputerPart
    {
        public int MaxTDP { get; set; }        // Какую мощность может охладить
        public bool IsWaterCooled { get; set; } // Водянка или воздух
    }
}