using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PC_Parts_Editor
{
    public partial class Form1 : Form
    {
        private AppDbContext _db;

        public Form1()
        {
            InitializeComponent();

            // 1. Инициализируем базу данных
            _db = new AppDbContext();
            _db.Database.EnsureCreated();

            if (comboType.Items.Count > 0)
            {
                comboType.SelectedIndex = 0;
            }

            // 2. Устанавливаем сортировку по умолчанию (0 - первый пункт в списке)
            // Это выберет "По названию (А-Я)" в твоем выпадающем списке
            if (comboSort.Items.Count > 0)
            {
                comboSort.SelectedIndex = 0;
            }

            // 3. Загружаем данные
            // Так как мы установили SelectedIndex, метод LoadData() 
            // внутри себя увидит sortIndex = 0 и применит нужную сортировку.
            LoadData();
        }


        // Метод для загрузки данных из БД в таблицу на экране
        private void LoadData()
        {
            // 1. Очистка и создание нового контекста
            if (_db != null) _db.Dispose();
            _db = new AppDbContext();

            // 2. Загружаем все данные из базы в память
            var allItems = _db.Parts.ToList();

            // 3. Формируем список ТОЛЬКО из 4 колонок
            var displayList = allItems.Select(p => new
            {
                p.Id,
                p.Name,
                p.Brand,
                p.Category
            }).ToList();

            // 4. Сортировка (обнови индексы согласно твоему ComboBox)
            int sortIndex = comboSort.SelectedIndex;
            IEnumerable<object> sortedData;

            switch (sortIndex)
            {
                case 0: // По категории
                    sortedData = displayList.OrderBy(x => x.Category) // 1. Сначала группируем по типу (Процессоры, Видеокарты...)
                    .ThenBy(x => x.Brand)    // 2. Внутри типа сортируем по производителю (AMD, Intel, NVIDIA...)
                    .ThenBy(x => x.Name);     // 3. Внутри производителя - по названию модели (i5, i7, i9...)
                    break;
                case 1: // По названию
                    sortedData = displayList.OrderBy(x => x.Name);
                    break;
                case 2: // По бренду
                    sortedData = displayList.OrderBy(x => x.Brand).ThenBy(x => x.Name);
                    break;
                case 3: // По ID
                    sortedData = displayList.OrderBy(x => x.Id);
                    break;


                default:
                    sortedData = displayList;
                    break;
            }

            // 5. Вывод в таблицу
            dgvParts.DataSource = null;
            dgvParts.DataSource = sortedData.ToList();

            // Запрещаем редактирование ID и настраиваем ширину (опционально)
            if (dgvParts.Columns["Id"] != null)
            {
                dgvParts.Columns["Id"].ReadOnly = true;
                dgvParts.Columns["Id"].Width = 50; // Компактный ID
            }
        }

        private void dgvParts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // 1. Получаем ID и ищем объект в базе
                int id = (int)dgvParts.Rows[e.RowIndex].Cells["Id"].Value;
                var part = _db.Parts.Find(id);

                if (part != null)
                {
                    // 2. Сначала заполняем ОБЩИЕ поля
                    txtName.Text = part.Name;
                    txtBrand.Text = part.Brand;

                    // 3. Устанавливаем категорию (это само откроет нужный GroupBox)
                    comboType.Text = part.Category;

                    // 4. Заполняем СПЕЦИФИЧНЫЕ поля для каждого типа
                    if (part is CpuPart cpu)
                    {
                        txtCpuSocket.Text = cpu.Socket;
                        numCpuCores.Text = cpu.Cores.ToString();
                        //numCpuFreq.Text = cpu.Frequency.ToString();
                        numCpuTdp.Text = cpu.TDP.ToString();
                    }
                    else if (part is GpuPart gpu)
                    {
                        numGpuVram.Text = gpu.VramGb.ToString();
                        numGpuLength.Text = gpu.LengthMm.ToString();
                        numGpuPsu.Text = gpu.RecommendedPSU.ToString();
                    }
                    else if (part is MotherboardPart mobo)
                    {
                        txtMoboSocket.Text = mobo.Socket;
                        comboMoboForm.Text = mobo.FormFactor;
                        comboMoboRam.Text = mobo.RamType;
                    }
                    else if (part is RamPart ram)
                    {
                        numRamSize.Text = ram.CapacityGb.ToString();
                        comboRamType.Text = ram.RamType;
                        numRamFreq.Text = ram.FrequencyMHz.ToString();
                    }
                    else if (part is StoragePart storage)
                    {
                        numStorageSize.Text = storage.CapacityGb.ToString();
                        comboStorageType.Text = storage.Type;
                        numStorageSpeed.Text = storage.ReadSpeed.ToString();
                    }
                    else if (part is PsuPart psu)
                    {
                        numPsuWatt.Text = psu.Wattage.ToString();
                        comboPsuEff.Text = psu.Efficiency;
                    }
                    else if (part is CasePart pcCase)
                    {
                        comboCaseForm.Text = pcCase.MaxFormFactor;
                        numCaseMaxGpu.Text = pcCase.MaxGpuLength.ToString();
                    }
                    else if (part is CoolerPart cooler)
                    {
                        numCoolerTdp.Text = cooler.MaxTDP.ToString();
                        chkIsWater.Checked = cooler.IsWaterCooled;
                    }


                    txtQuickInput.Text = GenerateQuickString(part);
                }
            }
        }

        // Обработчик кнопки "Добавить"
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 1. СОЗДАЕМ СЛОВАРЬ (Один раз на весь метод)
            var quickData = new Dictionary<string, string>();

            // 2. ПАРСИНГ СТРОКИ (Только если GroupBox включен и строка не пустая)
            if (gbSmartFill.Visible && !string.IsNullOrWhiteSpace(txtQuickInput.Text))
            {
                try
                {
                    quickData = txtQuickInput.Text.Split(',')
                        .Select(x => x.Split(':'))
                        .Where(x => x.Length == 2)
                        .ToDictionary(x => x[0].Trim().ToLower(), x => x[1].Trim());
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка формата умного ввода! Проверьте двоеточия и запятые.");
                    return; // Прерываем, если формат совсем плохой
                }
            }

            // 3. ОПРЕДЕЛЯЕМ КАТЕГОРИЮ (из строки ИЛИ из выпадающего списка)
            string cat = quickData.ContainsKey("cat") ? quickData["cat"] :
                         quickData.ContainsKey("category") ? quickData["category"] :
                         comboType.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(cat))
            {
                MessageBox.Show("Категория не определена! Выберите в списке или напишите cat:Название");
                return;
            }

            // 4. СОЗДАЕМ ОБЪЕКТ НУЖНОГО ТИПА
            ComputerPart part = CreatePartByCategory(cat);
            if (part == null)
            {
                MessageBox.Show("Неизвестная категория: " + cat);
                return;
            }

            // 5. ЗАПОЛНЯЕМ ОБЩИЕ ПОЛЯ (Сначала из GUI, потом из строки)
            part.Category = cat;
            part.Name = quickData.ContainsKey("name") ? quickData["name"] : txtName.Text.Trim();
            part.Brand = quickData.ContainsKey("brand") ? quickData["brand"] : txtBrand.Text.Trim();

            // 6. ЗАПОЛНЯЕМ СПЕЦИФИЧНЫЕ ПОЛЯ ИЗ ГРУПП-БОКСОВ
            FillFromGroupBoxes(part);

            // 7. ПРИМЕНЯЕМ УМНЫЙ ВВОД ПОВЕРХ (Если в словаре есть данные)
            if (quickData.Count > 0)
            {
                ApplyQuickData(part, quickData);
            }

            // 8. ВАЛИДАЦИЯ И ПРОВЕРКА НА ДУБЛИКАТ
            if (string.IsNullOrEmpty(part.Name)) { MessageBox.Show("Введите название!"); return; }

            bool isDuplicate = _db.Parts.Any(x =>
                x.Name.ToLower() == part.Name.ToLower() &&
                x.Brand.ToLower() == part.Brand.ToLower());

            if (isDuplicate)
            {
                MessageBox.Show($"Ошибка! {part.Brand} {part.Name} уже есть в базе.");
                return;
            }

            // 9. СОХРАНЕНИЕ
            _db.Parts.Add(part);
            _db.SaveChanges();

            txtQuickInput.Clear();
            LoadData();
            MessageBox.Show("Успешно добавлено!");
        }

        // Создание пустого объекта нужного класса
        private ComputerPart CreatePartByCategory(string cat)
        {
            switch (cat)
            {
                case "Процессор": return new CpuPart();
                case "Видеокарта": return new GpuPart();
                case "Материнская плата": return new MotherboardPart();
                case "Оперативная память": return new RamPart();
                case "Накопитель": return new StoragePart();
                case "Блок питания": return new PsuPart();
                case "Корпус": return new CasePart();
                case "Охлаждение": return new CoolerPart();
                default: return null;
            }
        }

        // Заполнение данных из тех полей, что нарисованы на форме (GroupBox)
        private void FillFromGroupBoxes(ComputerPart part)
        {
            // 1. Процессор (CPU)
            if (part is CpuPart cpu)
            {
                cpu.Socket = txtCpuSocket.Text;
                cpu.Cores = int.TryParse(numCpuCores.Text, out int c) ? c : 0;
                cpu.TDP = int.TryParse(numCpuTdp.Text, out int t) ? t : 0;
                //cpu.Frequency = double.TryParse(numCpuFreq.Text, out double f) ? f : 0;
            }
            // 2. Видеокарта (GPU)
            else if (part is GpuPart gpu)
            {
                gpu.VramGb = int.TryParse(numGpuVram.Text, out int v) ? v : 0;
                gpu.LengthMm = int.TryParse(numGpuLength.Text, out int l) ? l : 0;
                gpu.RecommendedPSU = int.TryParse(numGpuPsu.Text, out int r) ? r : 0;
            }
            // 3. Материнская плата (Motherboard)
            else if (part is MotherboardPart mobo)
            {
                mobo.Socket = txtMoboSocket.Text;
                mobo.FormFactor = comboMoboForm.Text;
                mobo.RamType = comboMoboRam.Text;
            }
            // 4. Оперативная память (RAM)
            else if (part is RamPart ram)
            {
                ram.CapacityGb = int.TryParse(numRamSize.Text, out int rs) ? rs : 0;
                ram.RamType = comboRamType.Text;
                ram.FrequencyMHz = int.TryParse(numRamFreq.Text, out int rf) ? rf : 0;
            }
            // 5. Накопитель (Storage)
            else if (part is StoragePart storage)
            {
                storage.CapacityGb = int.TryParse(numStorageSize.Text, out int ss) ? ss : 0;
                storage.Type = comboStorageType.Text;
                storage.ReadSpeed = int.TryParse(numStorageSpeed.Text, out int sp) ? sp : 0;
            }
            // 6. Блок питания (PSU)
            else if (part is PsuPart psu)
            {
                psu.Wattage = int.TryParse(numPsuWatt.Text, out int pw) ? pw : 0;
                psu.Efficiency = comboPsuEff.Text;
            }
            // 7. Корпус (Case)
            else if (part is CasePart pcCase)
            {
                pcCase.MaxFormFactor = comboCaseForm.Text;
                pcCase.MaxGpuLength = int.TryParse(numCaseMaxGpu.Text, out int mgl) ? mgl : 0;
            }
            // 8. Охлаждение (Cooler)
            else if (part is CoolerPart cooler)
            {
                cooler.MaxTDP = int.TryParse(numCoolerTdp.Text, out int mtdp) ? mtdp : 0;
                cooler.IsWaterCooled = chkIsWater.Checked;
            }
        }

        // ВСПОМОГАТЕЛЬНЫЙ МЕТОД ДЛЯ ВСЕХ ТИПОВ
        private void ApplyQuickData(ComputerPart part, Dictionary<string, string> data)
        {
            // Общие поля (можно перезаписать и их)


            if (part is CpuPart cpu)
            {
                if (data.TryGetValue("socket", out var s)) cpu.Socket = s;
                if (data.TryGetValue("cores", out var c)) cpu.Cores = int.Parse(c);
                if (data.TryGetValue("tdp", out var t)) cpu.TDP = int.Parse(t);
                //if (data.TryGetValue("freq", out var f)) cpu.Frequency = double.Parse(f);
            }
            else if (part is GpuPart gpu)
            {
                if (data.TryGetValue("vram", out var v)) gpu.VramGb = int.Parse(v);
                if (data.TryGetValue("length", out var l)) gpu.LengthMm = int.Parse(l);
                if (data.TryGetValue("psu", out var r)) gpu.RecommendedPSU = int.Parse(r);
            }
            else if (part is MotherboardPart mobo)
            {
                if (data.TryGetValue("socket", out var s)) mobo.Socket = s;
                if (data.TryGetValue("form", out var f)) mobo.FormFactor = f;
                if (data.TryGetValue("ram", out var r)) mobo.RamType = r;
            }
            else if (part is RamPart ram)
            {
                if (data.TryGetValue("size", out var s)) ram.CapacityGb = int.Parse(s);
                if (data.TryGetValue("type", out var t)) ram.RamType = t;
                if (data.TryGetValue("freq", out var f)) ram.FrequencyMHz = int.Parse(f);
            }
            else if (part is StoragePart st)
            {
                if (data.TryGetValue("size", out var s)) st.CapacityGb = int.Parse(s);
                if (data.TryGetValue("type", out var t)) st.Type = t;
                if (data.TryGetValue("speed", out var sp)) st.ReadSpeed = int.Parse(sp);
            }
            else if (part is PsuPart psu)
            {
                if (data.TryGetValue("watt", out var w)) psu.Wattage = int.Parse(w);
                if (data.TryGetValue("eff", out var e)) psu.Efficiency = e;
            }
            else if (part is CasePart cs)
            {
                if (data.TryGetValue("form", out var f)) cs.MaxFormFactor = f;
                if (data.TryGetValue("length", out var l)) cs.MaxGpuLength = int.Parse(l);
            }
            else if (part is CoolerPart cool)
            {
                if (data.TryGetValue("tdp", out var t)) cool.MaxTDP = int.Parse(t);
                if (data.TryGetValue("water", out var w)) cool.IsWaterCooled = w.ToLower() == "да" || w.ToLower() == "true";
            }
        }

        // Обработчик кнопки "Удалить"
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvParts.SelectedRows.Count > 0)
            {
                // Берем ID из выделенной строки
                var id = (int)dgvParts.SelectedRows[0].Cells["Id"].Value;
                var part = _db.Parts.Find(id);

                if (part != null)
                {
                    _db.Parts.Remove(part);
                    _db.SaveChanges();
                    LoadData();
                }
            }
        }



        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            // 1. Проверяем, выбрана ли строка в таблице
            if (dgvParts.CurrentRow == null)
            {
                MessageBox.Show("Пожалуйста, выберите строку в таблице для изменения!");
                return;
            }

            try
            {
                // 2. Получаем ID выбранной записи
                int id = (int)dgvParts.CurrentRow.Cells["Id"].Value;

                // 3. Ищем эту запись в базе данных
                var part = _db.Parts.Find(id);

                if (part != null)
                {
                    // 4. Обновляем ОБЩИЕ поля из обычных TextBox-ов
                    part.Name = txtName.Text.Trim();
                    part.Brand = txtBrand.Text.Trim();
                    // Категорию менять у созданного объекта в ORM нельзя (это сложно), 
                    // поэтому меняем только характеристики.

                    // 5. Обновляем СПЕЦИФИЧНЫЕ поля из GroupBox-ов
                    FillFromGroupBoxes(part);

                    // 6. ПРИМЕНЯЕМ УМНЫЙ ВВОД (если он включен и там есть текст)
                    if (gbSmartFill.Visible && !string.IsNullOrWhiteSpace(txtQuickInput.Text))
                    {
                        var quickData = txtQuickInput.Text.Split(',')
                            .Select(x => x.Split(':'))
                            .Where(x => x.Length == 2)
                            .ToDictionary(x => x[0].Trim().ToLower(), x => x[1].Trim());

                        ApplyQuickData(part, quickData);
                    }

                    // 7. СОХРАНЯЕМ ИЗМЕНЕНИЯ
                    _db.SaveChanges();

                    // 8. Обновляем интерфейс
                    LoadData();
                    MessageBox.Show("Запись успешно обновлена!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обновлении: " + ex.Message);
            }
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            LoadData();
            MessageBox.Show("Данные перезагружены из файла. Несохраненные правки сброшены.");
        }



        private void ToggleGroupBoxes(string category)
        {
            // Прячем абсолютно все GroupBox-ы
            gbCpu.Visible = false;
            gbGpu.Visible = false;
            gbMobo.Visible = false;
            gbRam.Visible = false;
            gbStorage.Visible = false;
            gbPsu.Visible = false;
            gbCase.Visible = false;
            gbCooler.Visible = false;

            // Показываем только тот, который соответствует категории
            switch (category)
            {
                case "Процессор": gbCpu.Visible = true; break;
                case "Видеокарта": gbGpu.Visible = true; break;
                case "Материнская плата": gbMobo.Visible = true; break;
                case "Оперативная память": gbRam.Visible = true; break;
                case "Накопитель": gbStorage.Visible = true; break;
                case "Блок питания": gbPsu.Visible = true; break;
                case "Корпус": gbCase.Visible = true; break;
                case "Охлаждение": gbCooler.Visible = true; break;
            }
        }

        // Не забудь привязать это к ComboBox!
        private void comboType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ToggleGroupBoxes(comboType.SelectedItem.ToString());
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void gbGpu_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox5_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void comboSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void gbSmartFill_Enter(object sender, EventArgs e)
        {
            // Если галочка стоит - показываем GroupBox, если нет - скрываем
            gbSmartFill.Visible = chkEnableSmart.Checked;

            // (Опционально) Если хочешь, чтобы обычные GroupBox-ы скрывались, 
            // когда включен умный ввод, можно добавить:
            // panelManualInput.Visible = !chkEnableSmart.Checked;
        }

        private void chkEnableSmart_CheckedChanged(object sender, EventArgs e)
        {
            // 1. Показываем/скрываем умную панель согласно галочке
            gbSmartFill.Visible = chkEnableSmart.Checked;

            // 2. Если галочка включена — гасим все остальные панели одной строкой
            if (chkEnableSmart.Checked)
            {
                gbCpu.Visible = gbGpu.Visible = gbMobo.Visible = gbRam.Visible =
                gbStorage.Visible = gbPsu.Visible = gbCase.Visible = gbCooler.Visible = false;
            }
            else
            {
                // 3. Если галочка снята — просто "симулируем" выбор категории, 
                // чтобы показалась нужная панель (тот метод, что мы писали раньше)
                comboType_SelectedIndexChanged(null, null);
            }
        }

        private string GenerateQuickString(ComputerPart part)
        {
            // Базовые поля, которые есть у всех
            string result = $"cat:{part.Category}, name:{part.Name}, brand:{part.Brand}";

            // Добавляем специфичные поля в зависимости от типа
            if (part is CpuPart cpu)
            {
                result += $", socket:{cpu.Socket}, cores:{cpu.Cores}, tdp:{cpu.TDP}, freq:{cpu.Frequency}";
            }
            else if (part is GpuPart gpu)
            {
                result += $", vram:{gpu.VramGb}, length:{gpu.LengthMm}, psu:{gpu.RecommendedPSU}";
            }
            else if (part is MotherboardPart mobo)
            {
                result += $", socket:{mobo.Socket}, form:{mobo.FormFactor}, ram:{mobo.RamType}";
            }
            else if (part is RamPart ram)
            {
                result += $", size:{ram.CapacityGb}, type:{ram.RamType}, freq:{ram.FrequencyMHz}";
            }
            else if (part is StoragePart st)
            {
                result += $", size:{st.CapacityGb}, type:{st.Type}, speed:{st.ReadSpeed}";
            }
            else if (part is PsuPart psu)
            {
                result += $", watt:{psu.Wattage}, eff:{psu.Efficiency}";
            }
            else if (part is CasePart cs)
            {
                result += $", form:{cs.MaxFormFactor}, length:{cs.MaxGpuLength}";
            }
            else if (part is CoolerPart cool)
            {
                string waterStr = cool.IsWaterCooled ? "да" : "нет";
                result += $", tdp:{cool.MaxTDP}, water:{waterStr}";
            }

            return result;
        }
    }
}
