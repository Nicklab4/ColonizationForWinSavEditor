# ColonizationForWinSavEditor
Editor for SAV files from "Colonization" for Windows

Ширина экрана в пикселах
1, 2  // int16

Высота экрана в пикселах
3, 4  // int16

Длинна "слова" которым закодирован цвет
5     // byte8

Размер палитры
6     // byte8

Палитра цветов
от 7 до (6+1)*3
Растровые данные




coldata8.dll res 101 - королевская лилия (спрайт)
82642F - E9
776347 - EA
675337 - EB




Первые 4 байта перед именем колонии - координаты колонии
33  30  53 74 2E 20 4C 6F 75 69 73
3   0   S  t  .     L  o  u  i  s
51i 48i

Этим же координатам должен соответствовать бит на карте инфраструктуры.

Блок индейских поселений
Первые 4 байта перед именем колонии - координаты поселения

Индейское поселение (сведения об одном поселении - 18 байт (12h))
01 - coord X
02 - coord Y
03 - Принадлежность поселения
04 - Второй бит служит флагом обучения в данном поселении
05 - кол-во атак которые может выдержать поселение
06 - миссия: FF - нет миссии, первая тетрада - принадлежность государству,
       вторая тетрада: 0000 - обычная миссия, 0001 - про миссия
       (непонятно, как оно запоминает каким миссионером основана миссия?
	   Так как при уничтожении поселения остаётся тот миссионер, который основал миссию.)
07 - Счётчик прироста наседения от 00 до каждый сезон +2 до 20 (+1 за пять лет или 10 сезонов )
08
09 - Товар на продажу 1
10 - Товар на продажу 2
11
12
13
14
15
16
17
18




Карта
57 по горизонатали - 58(i) 3A(h) 
70 по вертикали




Карта местности

00000000	00 Tundra
00000001	01 Desert
00000010	02 Plains
00000011	03 Praire
00000100	04 Grassland
00000101	05 Savannah
00000110	06 Marsh
00000111	07 Swamp

00001000	08 Boreal Forest (Tundra)
00001001	09 Scrub Forest (Desert)
00001010	0A Mixed Forest (Plains)
00001011	0B Broadleaf Forest (Praire)
00001100	0C Conifer Forest (Grassland)
00001101	0D Tropical Forest (Savannah)
00001110	0E Wetland Forest (Marsh)
00001111	0F Rain Forest(Swamp)

00011000	18 Arctic
00011001	19 Ocean
00011010	1A Sea Lane

00100000	20 Hill + Tundra
00100001	21 Hill + Desert
00100010	22 Hill + Plains
00100011	23 Hill + Praire
00100100	24 Hill + Grassland
00100101	25 Hill + Savannah
00100110	26 Hill + Marsh
00100111	27 Hill + Swamp

01000000	40 River + Tundra
01000001	41 River + Desert
01000010	42 River + Plains
01000011	43 River + Praire
01000100	44 River + Grassland
01000101	45 River + Savannah
01000110	46 River + Marsh
01000111	47 River + Swamp

01001000	48 River + Boreal Forest (Tundra)
01001001	49 River + Scrub Forest (Desert)
01001010	4A River + Mixed Forest (Plains)
01001011	4B River + Broadleaf Forest (Praire)
01001100	4C River + Conifer Forest (Grassland)
01001101	4D River + Tropical Forest (Savannah)
01001110	4E River + Wetland Forest (Marsh)
01001111	4F River + Rain Forest(Swamp)

01011001	59 River + Ocean

10100000	A0 Mountain + Tundra
10100001	A1 Mountain + Desert
10100010	A2 Mountain + Plains
10100011	A3 Mountain + Praire
10100100	A4 Mountain + Grassland
10100101	A5 Mountain + Savannah
10100110	A6 Mountain + Marsh
10100111	A7 Mountain + Swamp

11000000	C0 Major River + Tundra
11000001	C1 Major River + Desert
11000010	C2 Major River + Plains
11000011	C3 Major River + Praire
11000100	C4 Major River + Grassland
11000101	C5 Major River + Savannah
11000110	C6 Major River + Marsh
11000111	C7 Major River + Swamp

11001000	C8 Major River + Boreal Forest (Tundra)
11001001	C9 Major River + Scrub Forest (Desert)
11001010	CA Major River + Mixed Forest (Plains)
11001011	CB Major River + Broadleaf Forest (Praire)
11001100	CC Major River + Conifer Forest (Grassland)
11001101	CD Major River + Tropical Forest (Savannah)
11001110	CE Major River + Wetland Forest (Marsh)
11001111	CF Major River + Rain Forest(Swamp)

11011001	D9 Major River + Ocean

1050(h) - 4176(i) - смещение карты инфраструктуры относительно карты местности




Карта инфраструктуры
+--------- 8й бит - 
|
|+-------- 7й бит - флаг поля
||
||+------- 6й бит - бит тихого океана
|||
|||+------ 5й бит - клетка занята колонией
||||
||||+----- 4й бит - дорога
|||||
|||||+---- 3й бит - 
||||||
||||||+--- 2й бит - colony flag
|||||||
|||||||+-- 1й бит - unit flag
||||||||
11011001




Карта отношений
+--------- 8й бит - голландия
|
|+-------- 7й бит - испания
||
||+------- 6й бит - 
|||
|||+------ 5й бит - 
||||
||||+----- 4й бит - 
|||||
|||||+---- 3й бит - Lake
||||||
||||||+--- 2й бит - Land
|||||||
|||||||+-- 1й бит - Ocean
||||||||
11011001


0000     (0i) анг
0001     (1i) фр
0010     (2i) исп
0011     (3i) гол


0100     (4i) Inca
0101     (5i) Azteck
0110     (6i) aravac
0111     (7i) irocious
1000     (8i) Cherokee
1001     (9i) apache
1010     (10i) siu
1011     (11i) Tupi

1111     (15i) wilderness

00100010 Spain
00010010 France
00100001 spain ocean
00000001 ang ocean
11110001 ocean


Карта Видимости
+--------- 8й бит - голландия
|
|+-------- 7й бит - испания
||
||+------- 6й бит - 
|||
|||+------ 5й бит - берег 
||||
||||+----- 4й бит - дорога
|||||
|||||+---- 3й бит - 
||||||
||||||+--- 2й бит - colony flag
|||||||
|||||||+-- 1й бит - unit flag
||||||||
11011001



20h - 0 - 1 переход хода? 0 можно ходить 1 нельзя

22h - 88 - 91

2Ah - 42i - Количество индейских поселений (сведения об одном поселении - 18 байт (12h))

2C-2Dh - 16int - кол-во отрядов (сведения об одном отряде - 28 байт (1Сh))

77h 119i  -120i

2Eh - 46i - кол-во городов (сведения об одном городе - 202 байта (CAh))



186h - начинаются города

после городов идут отряды

после отрядов идёт информация о игроках
4F2h - 1266i /4 = 316i на игрока

1410h
142Ch - 1Ch 28i


Отряд занимет 26 байт
01- 31h - 49i coord X
02- 26h - 38i coord Y
03- 04h - Тип отряда
04- 42h - принадлежность стране первые 4 бита
	0000 - 00i - 00h англия
	0001 - 01i - 01h франция
	0010 - 02i - 02h испания
	0011 - 03i - 03h голландия
	0100 - 04i - 04h inca
		05h ацтеки
		06h араваки
		07h ирокезы
		08h чероки
		09h апачи
		0Ah Сиу
		0Bh Тупи
		0Ch ??
		0Dh xxxx
		
05- 00h - Тип отряда
		00h Уголовник
		01h Уголовник солдат
		02h Уголовник Пионер 236 тоолс
		03h Уголовник Миссионер
		04h Уголовник Драгун
		05h Уголовник Скаут
		06h Регулярный солдат
		07h Уголовник Драгун конт. армии
		08h Регулярная Каваллерия
		09h Уголовник Солдат конт. армии
		0Ah Сокровище 2600
		0Bh Артиллерия
		0Ch Вагон
		0Dh Каравелла
		0Eh торговое судно
		0Fh Галеон
		10h пиратский корабль
		11h фрегат
		12h Мановар
		13h Бравес
		14h Вооруженный Бравес
		15h Бравес на коне
		16h Конный инд воин
06- 0Bh - Количество сделанных ходов. Отряды с 1м ходом = 3i, отряды с 2мя ходами = 6i, отряды с 4мя ходами = 12i (0Ch)
07- 00
08- 00
09- 00 - Статус отряда 01 Сентри 02 -T 03 -GoTo координаты
10- coord X
11- coord Y
12
13 - 02h - Кол-во слотов загрузки / трюмов
14 - 11011100 - груз в трюме 1 и 2- значение делится на две тетрады и каждая тетрада означает товар
     например - 1101 1100 - Торговые товары и пОльта
	 1111 - 15i / 0Fh - Мушкеты
	 1110 - 14i / 0Eh - Tools
	 1101 - 13i / 0Dh - Trade Goods
	 1100 - 12i / 0Ch - Coats
	 1011 - 11i / 0Bh - Cloth
	 1010 - 10i / 0Ah - Cigars
	 1001 - 09i / 09h - Rum
	 1000 - 08i / 08h - Horses
	 0111 - 07i / 07h - Silver
	 0110 - 06i / 06h - Ore
	 0101 - 05i / 05h - Lumber
	 0100 - 04i / 04h - Furs
	 0011 - 03i / 03h - Cotton
	 0010 - 02i / 02h - Tobaco
	 0001 - 01i / 01h - Sugar
	 0000 - 00i / 00h - Food
15 - груз в трюме 3 и 4
16 - груз в трюме 5 и 6
17 - заполненность слота / трюма 1 - FFh - означает конец груза
18 - заполненность слота / трюма 2 - FFh - означает конец груза
19 - заполненность слота / трюма 3 - FFh - означает конец груза
20 - заполненность слота / трюма 4 - FFh - означает конец груза
21 - заполненность слота / трюма 5 - FFh - означает конец груза
22 - заполненность слота / трюма 6 - FFh - означает конец груза
23 - 
24 - 00011001

	 00000000	00h	0 Farmer
	 00000001	01h	1 Indentured Servants
	 00000010	02h	2 Master Tobaco Planter
	 00000011	03h	3 Master Cotton Planters
	 00000100	04h	4 Expert Fur Trapper
	 00000101	05h	5 Lumberjack
	 00000110	06h	6 Ore Miner
	 00000111	07h	7 Silver Miner
	 00001000	08h	8 Fisherman
	 00001001	09h	9 Master Distiller
	 00001010	0Ah	10 Master Tobacconist
	 00001011	0Bh	11 Master Weawers
	 00001100	0Ch	12 Master Fur Traders
	 00001101	0Dh	13 Master Carpenters
	 00001110	0Eh	14 Master Blacksmiths
	 00001111	0Fh	15 Master Gunsmiths
	 00010000	10h	16 Firebrand Peachers
	 00010001	11h	17 Elder Statesmen
	 00010010	12h	18 Expert Teachers (не реализованный тип)
	 00010011	13h	19 Free Colonists
	 00010100	14h	20 Hardy Pioneers
	 00010101	15h	21 Veteran Soldiers
	 00010110	16h	22 Seasoned Scouts
	 00010111	17h	23 Veteran Dragoons (Без лошадей и оружия)
	 00011000	18h	24 Jesuit Missionaries (В виде колониста)
	 00011001	19h	25 Indentured Servants
	 00011010	1Ah	26 Petty Criminals
	 00011011	1Bh	27 Indian Converts
	 00011100	1Ch	28 Free Colonists
	 00011101	1Dh	29  Colonists (NULL) Выглядит как Armed Braves
	 00011110	1Eh	30  Colonists (Peter Stuvesant) Выглядит как Horsed Braves
	 00011111	1Fh	31  Colonists (Coast) Выглядит как Armed Horsed Braves
	 00100000	20h	32  Colonists (NULL) Иконка индейская счастливая
	 27 Colonists (NULL) Иконка индейская обычная
	 28 Colonists (NULL) Иконка индейская раздраженная
	 00100011	29 Colonists (NULL) Иконка индейская война
	 29 Colonists (NULL) Иконка индейская ненависть
	 30 Colonists (NULL) Красный Фажок над городом
25 - 
26 - 


Внутри города смещения:
9Bh-BAh - значения складов в городе

