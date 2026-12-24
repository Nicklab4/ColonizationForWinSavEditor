using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace ColonizationForWinSavEditor
{
    class Program
    {
        static byte[] savFileArr; // Массив в который записываются данные из файла сохранения

        [Flags]
        enum TerrainInfr: byte
        {
            NullFlag = 0,   // 0000 0000

            FUnit = 1,      // 0000 0001
            FColony = 2,    // 0000 0010
            FUnkn3 = 4,     // 0000 0100
            FRoad  = 8,     // 0000 1000
            FCoast = 16,    // 0001 0000
            FUnkn6 = 32,    // 0010 0000
            FField = 64,    // 0100 0000
            FUnkn8 = 128    // 1000 0000
        }

        [Flags]
        enum TerrainType : byte
        {
            tTundra = 0x00,    // 0000 0000,    // 00 Tundra

            tDesert = 0x01,    // 0000 0001,    // 01 Desert
            tPlains = 0x02,    // 0000 0010,    // 02 Plains
            tPraire = 0x03,    // 0000 0011,    // 03 Praire
            tGrass  = 0x04,    // 0000 0100,    // 04 Grassland
            tSavan  = 0x05,    // 0000 0101,    // 05 Savannah
            tMarsh  = 0x06,    // 0000 0110,    // 06 Marsh
            tSwamp  = 0x07,    // 0000 0111,    // 07 Swamp

            tWaterL = 0x10,    // 0001 0000,    // 10 WaterLand Такая клетка не встречается

            tArctic = 0x18,    // 0001 1000,    // 18 Arctic
            tOcean  = 0x19,    // 0001 1001,    // 19 Ocean
            tSeaLan = 0x1A,    // 0001 1010,    // 1A Sea Lane

            tForest = 0x08,    // 0000 1000,    // 08 Boreal Forest (Tundra)
            tHill   = 0x20,    // 0010 0000,    // 20 Hill + Tundra
            tRiver  = 0x40,    // 0100 0000,    // 40 River + Tundra

            //          tOceanR = 0101 1001,    // 59 River + Ocean

            tMount  = 0xA0,    // 1010 0000,    // A0 Mountain + Tundra
            tMRiver = 0xC0     // 1100 0000     // C0 Major River + Tundra

            //tOceanMR =          1101 1001     // D9 Major River + Ocean
        }


        static void Main(string[] args)
        {
            byte coordX;
            byte coordY;
            byte coordX2;
            byte coordY2;
            int choise;

            Console.WriteLine("Укажите год файла сохранения:");
            int fileYear = int.Parse(Console.ReadLine());

            string path = @"C:\colonization(win)\SPA" + fileYear + ".SAV";


            // чтение файла
            if (File.Exists(path))
            {
                using (FileStream fs = new FileStream(path, FileMode.Open))
                {
                    BinaryReader binReader = new BinaryReader(fs);

                    savFileArr = new byte[fs.Length];
                    binReader.Read(savFileArr, 0, (int)savFileArr.Length);
                }
            }


            // Сохранение бакфайла
            using (FileStream fs = new FileStream(path + "2", FileMode.OpenOrCreate))
            {
                // Create the writer for data.
                using (BinaryWriter bw = new BinaryWriter(fs))
                {
                    // Write data to Test.data.
                    for (int i = 0; i < savFileArr.Length; i++)
                    {
                        bw.Write(savFileArr[i]);
                    }
                }
            }

            do
            {


                // Выбор действия:
                // 1 - перенести город колонистов,
                // 2 - перенести поселение индейцев,
                // 3 - редактировать местность
                do
                {
                    Console.WriteLine(@"Определите действие:
    1 - перенести город колонистов,
    2 - перенести поселение индейцев,
    3 - редактировать местность,
    0 - выход из программы");
                    choise = int.Parse(Console.ReadLine());
                    if (choise >= 0 && choise <= 3)
                        break;
                    else
                        Console.WriteLine("Неверный выбор, значение должно быть в пределах от 0 до 3");
                } while (true);


                // Выход
                if (choise == 0)
                    break;


                // Ввод начальных координат
                coordX = MapCoordInput(true);
                coordY = MapCoordInput(false);


                // со смещения 0x186 - начинаются города
                // by[0x2E] - 46i - кол-во городов (сведения об одном городе - 202 байта (CAh))
                //
                // by[0x2C] - 44i - кол-во отрядов (сведения об одном отряде - 28 байт (1Сh))
                //
                // после отрядов идёт какая-то область в 1266 байт
                // by[0x2A] - 42i - кол-во индейских поселений (сведения об одном поселении - 18 байт (1Сh))
                // после индейских поселений идёт какая-то область в 1349 байтов


                //Console.WriteLine("Кол-во отрядов - " + cUnit);

                int mapStart = 0x186 + savFileArr[0x2E] * 202 + BitConverter.ToInt16(savFileArr, 0x2C) * 28 + 1266 + savFileArr[0x2A] * 18 + 1349;
                Console.WriteLine("Старт карты - " + mapStart.ToString("X"));

                //int cUnit = BitConverter.ToInt16(by, 0x2C);
                //int movCity = 0x186 + by[0x2E] * 202;
                //int movUnit = 0x186 + by[0x2E] * 202 + cUnit * 28;
                //int movCamp = 0x186 + by[0x2E] * 202 + cUnit * 28 + 1266 + by[0x2A] * 18;
                //Console.WriteLine("кол-во городов - " + by[0x2E].ToString());
                //Console.WriteLine("Смещение городов - " + movCity.ToString("X"));
                //Console.WriteLine("кол-во отрядов - " + cUnit);
                //Console.WriteLine("Смещение отрядов - " + movUnit.ToString("X"));
                //Console.WriteLine("кол-во индейских поселений - " + by[0x2A].ToString());
                //Console.WriteLine("Смещение индейских поселений - " + movCamp.ToString("X"));

                // Координата на карте рельефа
                long coordOnTerrainMap = mapStart + coordY * 58 + coordX;
                // Координата на карте инфраструктуры
                long coordOnInfraMap = coordOnTerrainMap + 0x1050;
                long coordOnXMap = coordOnInfraMap + 0x1050;

                Console.WriteLine("Координата на карте рельефа  - - - - " + coordOnTerrainMap.ToString("X"));
                Console.WriteLine("Координата на карте инфраструктуры - " + coordOnInfraMap.ToString("X"));
                Console.WriteLine("Координата на карте вляния - - - - - " + coordOnXMap.ToString("X"));


                // перенести город колонистов
                if (choise == 1)
                {
                    coordX2 = MapCoordInput(true);
                    coordY2 = MapCoordInput(false);

                    long coordOnTerrainMap2 = mapStart + coordY2 * 58 + coordX2;
                    long coordOnInfraMap2 = coordOnTerrainMap2 + 0x1050;

                    // описать область городов от и до
                    for (int i = 0x186; i < (0x186 + savFileArr[0x2E] * 202 - 1); i++)
                    {
                        if (savFileArr[i] == coordX && savFileArr[i + 1] == coordY)
                        {
                            // установка новых координат в координаты города
                            savFileArr[i] = coordX2;
                            savFileArr[i + 1] = coordY2;
                        }
                    }

                    // удаление информации по старому местоположению
                    if (((TerrainInfr)savFileArr[coordOnInfraMap] & TerrainInfr.FColony) == TerrainInfr.FColony)
                    {
                        savFileArr[coordOnInfraMap] -= (byte)TerrainInfr.FColony;
                        savFileArr[coordOnInfraMap2] += (byte)TerrainInfr.FColony;

                        //смена значений
                        byte temp = savFileArr[coordOnInfraMap + 0x1050];
                        savFileArr[coordOnInfraMap + 0x1050] = savFileArr[coordOnInfraMap2 + 0x1050];
                        savFileArr[coordOnInfraMap2 + 0x1050] = temp;

                    }
                }


                // перенести поселение индейцев
                if (choise == 2)
                {
                    coordX2 = MapCoordInput(true);
                    coordY2 = MapCoordInput(false);

                    long coordOnTerrainMap2 = mapStart + coordY2 * 58 + coordX2;
                    long coordOnInfraMap2 = coordOnTerrainMap2 + 0x1050;

                    // со смещения 0x186 - начинаются города
                    // by[0x2E] - 46i - кол-во городов (сведения об одном городе - 202 байта (CAh))
                    //
                    // by[0x2C] - 44i - кол-во отрядов (сведения об одном отряде - 28 байт (1Сh))
                    //
                    // после отрядов идёт какая-то область в 1266 байт
                    // by[0x2A] - 42i - кол-во индейских поселений (сведения об одном поселении - 18 байт (1Сh))
                    // после индейских поселений идёт какая-то область в 1349 байт

                    // описать область индейских поселений
                    int startIndianWillage = 0x186 + savFileArr[0x2E] * 202 + BitConverter.ToInt16(savFileArr, 0x2C) * 28 + 1266;
                    for (int i = startIndianWillage; i < (startIndianWillage + savFileArr[0x2A] * 18 - 1); i++)
                    {
                        if (savFileArr[i] == coordX && savFileArr[i + 1] == coordY)
                        {
                            // установка новых координат в координаты города
                            savFileArr[i] = coordX2;
                            savFileArr[i + 1] = coordY2;

                            Console.WriteLine("Начало поселений индейцев - " + startIndianWillage);
                            Console.WriteLine("Конец поселений индейцев - " + (startIndianWillage + savFileArr[0x2A] * 18 - 1));
                        }
                    }

                    // удаление информации по старому местоположению
                    if (((TerrainInfr)savFileArr[coordOnInfraMap] & TerrainInfr.FColony) == TerrainInfr.FColony)
                    {
                        //проверка, есть ли в деревне отряды
                        if (((TerrainInfr)savFileArr[coordOnInfraMap] & TerrainInfr.FUnit) == TerrainInfr.FUnit)
                        {
                            // поиск индейского отряда находящегося в деревне
                            int startIndianUnit = 0x186 + savFileArr[0x2E] * 202;

                            //Смена координат у индейского отряда.
                            for (int i = startIndianUnit; i < (startIndianUnit + BitConverter.ToInt16(savFileArr, 0x2C) * 28 - 1); i++)
                            {
                                if (savFileArr[i] == coordX && savFileArr[i + 1] == coordY)
                                {
                                    // установка новых координат в координаты города
                                    savFileArr[i] = coordX2;
                                    savFileArr[i + 1] = coordY2;
                                }
                            }

                            //смена значений на слое инфраструктуры
                            savFileArr[coordOnInfraMap] -= (byte)TerrainInfr.FUnit;
                            savFileArr[coordOnInfraMap2] += (byte)TerrainInfr.FUnit;
                        }

                        //смена значений на слое инфраструктуры
                        savFileArr[coordOnInfraMap] -= (byte)TerrainInfr.FColony;
                        savFileArr[coordOnInfraMap2] += (byte)TerrainInfr.FColony;

                        //смена значений на слое отрядов
                        byte temp = savFileArr[coordOnInfraMap + 0x1050];
                        savFileArr[coordOnInfraMap + 0x1050] = savFileArr[coordOnInfraMap2 + 0x1050];
                        savFileArr[coordOnInfraMap2 + 0x1050] = temp;

                    }
                }


                // редактировать местность
                if (choise == 3)
                {

                    // Отображение информации о рельефе клетки
                    Console.WriteLine(coordOnInfraMap.ToString("X"));
                    Console.WriteLine(savFileArr[coordOnInfraMap]);
                    Console.WriteLine("Клетка содержит дорогу - " +
                        (((TerrainInfr)savFileArr[coordOnInfraMap] & TerrainInfr.FRoad) == TerrainInfr.FRoad ? "Yes" : "No"));
                    Console.WriteLine("Клетка содержит поля - " +
                        (((TerrainInfr)savFileArr[coordOnInfraMap] & TerrainInfr.FField) == TerrainInfr.FField ? "Yes" : "No"));
                    Console.WriteLine();
                    //Console.WriteLine("{0,3} - {1}", savFileArr[coordOnInfraMap],
                    //    ((TerrainInfr)savFileArr[coordOnInfraMap]).ToString());

                    //    tWaterL = 0x10,    // 0001 0000,    // 10 WaterLand Такая клетка не встречается
                    //    tArctic = 0x18,    // 0001 1000,    // 18 Arctic
                    //    tOcean = 0x19,     // 0001 1001,    // 19 Ocean
                    //    tSeaLan = 0x1A,    // 0001 1010,    // 1A Sea Lane
                    //    tOceanR = 0x59     // 0101 1001,    // 59 River + Ocean
                    //    tOceanMR = 0xD9    // 1101 1001     // D9 Major River + Ocean

                    if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tWaterL) == TerrainType.tWaterL)
                    {
                        if (savFileArr[coordOnTerrainMap] == 0x18)
                            Console.WriteLine("Arctic");

                        else if (savFileArr[coordOnTerrainMap] == 0x1A)
                            Console.WriteLine("Sea Lane");

                        else if (savFileArr[coordOnTerrainMap] == 0x19)
                            Console.WriteLine("Ocean");

                        else if (savFileArr[coordOnTerrainMap] == 0x59)
                            Console.WriteLine("Ocean + River");

                        else if (savFileArr[coordOnTerrainMap] == 0xD9)
                            Console.WriteLine("Ocean + Major River");

                    }

                    //    tTundra = 0x00,    // 0000 0000,    // 00 Tundra
                    //    tDesert = 0x01,    // 0000 0001,    // 01 Desert
                    //    tPlains = 0x02,    // 0000 0010,    // 02 Plains
                    //    tPraire = 0x03,    // 0000 0011,    // 03 Praire
                    //    tGrass = 0x04,     // 0000 0100,    // 04 Grassland
                    //    tSavan = 0x05,     // 0000 0101,    // 05 Savannah
                    //    tMarsh = 0x06,     // 0000 0110,    // 06 Marsh
                    //    tSwamp = 0x07,     // 0000 0111,    // 07 Swamp
                    //    tForest = 0x08,    // 0000 1000,    // 08 Forest
                    //    tHill = 0x20,      // 0010 0000,    // 20 Hill + Tundra
                    //    tRiver = 0x40,     // 0100 0000,    // 40 River + Tundra
                    //    tMount = 0xA0,     // 1010 0000,    // A0 Mountain + Tundra
                    //    tMRiver = 0xC0     // 1100 0000     // C0 Major River + Tundra
                    else
                    {
                        if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tSwamp) == TerrainType.tSwamp)
                            Console.Write("Swamp");

                        else if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tMarsh) == TerrainType.tMarsh)
                            Console.Write("Marsh");

                        else if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tSavan) == TerrainType.tSavan)
                            Console.Write("Savannah");

                        else if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tGrass) == TerrainType.tGrass)
                            Console.Write("Grassland");

                        else if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tPraire) == TerrainType.tPraire)
                            Console.Write("Praire");

                        else if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tPlains) == TerrainType.tPlains)
                            Console.Write("Plains");

                        else if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tDesert) == TerrainType.tDesert)
                            Console.Write("Desert");

                        else
                            Console.Write("Tundra");


                        if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tMRiver) == TerrainType.tMRiver)
                            Console.Write(" + Major River");

                        else if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tMount) == TerrainType.tMount)
                            Console.Write(" + Mount");

                        else if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tRiver) == TerrainType.tRiver)
                            Console.Write(" + River");

                        else if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tHill) == TerrainType.tHill)
                            Console.Write(" + Hill");

                        else if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tForest) == TerrainType.tForest)
                            Console.Write(" + Forest");
                    }

                    Console.WriteLine();

                    // Выбор действия:
                    // 1 - добавить / удалить дорогу,
                    // 2 - добавить / удалить поле,
                    // 3 - добавить / удалить лес,
                    // 4 - редактировать местность
                    do
                    {
                        Console.WriteLine(@"Выбор действия:
1 - добавить / удалить дорогу,
2 - добавить / удалить поле,
3 - добавить / удалить лес,
4 - преобразовать: -> холм -> в гору -> в равнину ->,
5 - редактировать местность,
0 - выход из меню");
                        choise = int.Parse(Console.ReadLine());
                        if (choise >= 0 && choise <= 5)
                            break;
                        else
                            Console.WriteLine("Неверный выбор, значение должно быть в пределах от 0 до 5");
                    } while (true);

                    if (choise == 0)
                        break;

                    if (choise == 1)
                        RoadBE(coordOnTerrainMap);

                    if (choise == 2)
                        FieldBE(coordOnTerrainMap);

                    if (choise == 3)
                        ForestBE(coordOnTerrainMap);

                    if (choise == 4)
                        HillBE(coordOnTerrainMap);

                    if (choise == 5)
                        Console.WriteLine("Ещё не реализовано"); ;

                    Console.WriteLine();
                }


            } while (true);

            // Сохранение файла
            using (FileStream fs = new FileStream(path, FileMode.OpenOrCreate))
            {
                // Create the writer for data.
                using (BinaryWriter bw = new BinaryWriter(fs))
                {
                    // Write data to Test.data.
                    for (int i = 0; i < savFileArr.Length; i++)
                    {
                        bw.Write(savFileArr[i]);
                    }
                }
            }

            Console.WriteLine("Программа завершена, нажмите любую клавишу.");
            Console.ReadLine();
        }



        /// <summary>
        /// Метод выдаёт запрос о вводе координат X - true, Y - false
        /// </summary>
        /// <param name="axis">X - true, Y - false</param>
        /// <returns></returns>
        private static byte MapCoordInput(bool axis)
        {
            byte coord;
            byte coordRange;
            char coordString;

            if (axis)
            {
                coordRange = 58;
                coordString = 'X';
            }
            else
            {
                coordRange = 71;
                coordString = 'Y';
            }

            do
            {
                Console.WriteLine("Укажите координату " + coordString);
                coord = byte.Parse(Console.ReadLine());
                if (coord > 0 && coord <= coordRange)
                    break;
                else
                    Console.WriteLine("Неверный диапазон, координата должен быть в пределах от  1 до " + coordRange);

            } while (true);

            return coord;
        }


        /// <summary>
        /// Добавление дороги если нет или удаление дороги если есть.
        /// </summary>
        /// <param name="coordOnInfraMap">Координата на карте рельефа</param>
        private static void RoadBE(long coordOnInfraMap)
        {
            if (((TerrainInfr)savFileArr[coordOnInfraMap] & TerrainInfr.FRoad) != TerrainInfr.FRoad)
                savFileArr[coordOnInfraMap] += (byte)TerrainInfr.FRoad;
            else
                savFileArr[coordOnInfraMap] -= (byte)TerrainInfr.FRoad;
        }


        /// <summary>
        /// Добавление леса и удаление поля/холма/горы если нет леса или удаление леса если есть.
        /// </summary>
        /// <param name="coordOnTerrainMap">Координата на карте рельефа</param>
        private static void ForestBE(long coordOnTerrainMap)
        {
            if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tForest) != TerrainType.tForest)
            {
                savFileArr[coordOnTerrainMap] += (byte)TerrainType.tForest;
                if (((TerrainInfr)savFileArr[coordOnTerrainMap + 0x1050] & TerrainInfr.FField) == TerrainInfr.FField)
                    savFileArr[coordOnTerrainMap + 0x1050] -= (byte)TerrainInfr.FField;
                if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tMount) == TerrainType.tMount)
                    savFileArr[coordOnTerrainMap] -= (byte)TerrainType.tMount;
                if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tHill) == TerrainType.tHill)
                    savFileArr[coordOnTerrainMap] -= (byte)TerrainType.tHill;
            }
            else
                savFileArr[coordOnTerrainMap] -= (byte)TerrainType.tForest;
        }


        /// <summary>
        /// Добавление поля и удаление леса/холма/горы если нет поля, или удаление поля если есть.
        /// </summary>
        /// <param name="coordOnTerrainMap">Координата на карте рельефа</param>
        private static void FieldBE(long coordOnTerrainMap)
        {
            if (((TerrainInfr)savFileArr[coordOnTerrainMap + 0x1050] & TerrainInfr.FField) != TerrainInfr.FField)
            {
                savFileArr[coordOnTerrainMap + 0x1050] += (byte)TerrainInfr.FField;
                if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tForest) == TerrainType.tForest)
                    savFileArr[coordOnTerrainMap] -= (byte)TerrainType.tForest;
                if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tMount) == TerrainType.tMount)
                    savFileArr[coordOnTerrainMap] -= (byte)TerrainType.tMount;
                if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tHill) == TerrainType.tHill)
                    savFileArr[coordOnTerrainMap] -= (byte)TerrainType.tHill;

            }
            else
                savFileArr[coordOnTerrainMap + 0x1050] -= (byte)TerrainInfr.FField;
        }

        /// <summary>
        /// Преобразование в равнину, затем в холм, затем в гору и снова в равнину. 
        /// </summary>
        /// <param name="coordOnTerrainMap"></param>
        private static void HillBE(long coordOnTerrainMap)
        {
            if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tForest) == TerrainType.tForest)
                savFileArr[coordOnTerrainMap] -= (byte)TerrainType.tForest;
            if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tMount) == TerrainType.tMount)
            {
                savFileArr[coordOnTerrainMap] -= (byte)TerrainType.tMount;
            }
            if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tHill) == TerrainType.tHill)
            {
                savFileArr[coordOnTerrainMap] -= (byte)TerrainType.tHill;
                savFileArr[coordOnTerrainMap] += (byte)TerrainType.tMount;
            }
            if (((TerrainType)savFileArr[coordOnTerrainMap] & TerrainType.tHill) != TerrainType.tHill)
                savFileArr[coordOnTerrainMap] += (byte)TerrainType.tHill;
        }
    }
}
