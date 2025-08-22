using TestArray.Console.Models;

var ogrenciAdiSoyadi1 = "Bora Saglam";
var ogrenciYasi1=21;
var ogrenciCinsiyeti1 = "Erkek";

var ogrenciAdiSoyadi2 = "Ada Saglam";
var ogrenciYasi2 = 13;
var ogrenciCinsiyet2 = "Kiz";


var ogrenciAdiSoyadi3 = "Mustafa Hepsarilar";
var ogrenciYasi3 = 52;
var ogrenciCinsiyeti3 = "Erkek";


var ogrenciAdiSoyadi4 = "Baris Saglam";
var ogrenciYasi4 = 48;
var ogrenciCinsiyeti4 = "Erkek";


var ogrenciAdiSoyadi5 = "Zeynep Saglam";
var ogrenciYasi5 = 50;
var ogrenciCinsiyeti5 = "Kiz";

Console.WriteLine($"1. ogrencinin adi-soyadi: {ogrenciAdiSoyadi1}");
Console.WriteLine($"1. ogrencinin yasi: {ogrenciYasi1}");
Console.WriteLine($"1. ogrencinin cinsiyeti: {ogrenciCinsiyeti1}\n");

Console.WriteLine($"2. ogrencinin adi-soyadi: {ogrenciAdiSoyadi2}");
Console.WriteLine($"2. ogrencinin yasi: {ogrenciYasi2}");
Console.WriteLine($"2. ogrencinin cinsiyeti: {ogrenciCinsiyet2}\n");

Console.WriteLine($"3. ogrencinin adi-soyadi: {ogrenciAdiSoyadi3}");
Console.WriteLine($"3. ogrencinin yasi: {ogrenciYasi3}");
Console.WriteLine($"3. ogrencinin cinsiyeti: {ogrenciCinsiyeti3}\n");

Console.WriteLine($"4. ogrencinin adi-soyadi: {ogrenciAdiSoyadi4}");
Console.WriteLine($"4. ogrencinin yasi: {ogrenciYasi4}");
Console.WriteLine($"4. ogrencinin cinsiyeti: {ogrenciCinsiyeti4}\n");

Console.WriteLine($"5. ogrencinin adi-soyadi: {ogrenciAdiSoyadi5}");
Console.WriteLine($"5. ogrencinin yasi: {ogrenciYasi5}");
Console.WriteLine($"5. ogrencinin cinsiyeti: {ogrenciCinsiyeti5}\n");

Ogrenci[] sinif = new Ogrenci[12];

sinif[0] = new Ogrenci
{
    AdiSoyadi = "Yesim Ormanci",
    Yas = 42,
    Cinsiyet = "Kadin"
};

sinif[1] = new Ogrenci
{
    AdiSoyadi = "Seckin Kilic",
    Yas = 50,
    Cinsiyet = "Erkek"
};

sinif[2] = new Ogrenci
{
    AdiSoyadi = "Nazli Yilmaz",
    Yas = 18,
    Cinsiyet = "Kadin"
};

sinif[3] = new Ogrenci
{
    AdiSoyadi = "Fatma Kocaaslan",
    Yas = 52,
    Cinsiyet = "Kadin"
};

sinif[4] = new Ogrenci
{
    AdiSoyadi = "Alper Taskan",
    Yas = 30,
    Cinsiyet = "Erkek"
};

Console.WriteLine("Array ve Class Kullanimi\n");

Console.WriteLine($"1. ogrenci adi-soyadi: {sinif[0].AdiSoyadi}");
Console.WriteLine($"1. ogrencinin yasi: {sinif[0].Yas}");
Console.WriteLine($"1. ogrencinin cinsiyeti: {sinif[0].Cinsiyet}\n");

Console.WriteLine($"2. ogrenci adi-soyadi: {sinif[1].AdiSoyadi}");
Console.WriteLine($"2. ogrencinin yasi: {sinif[1].Yas}");
Console.WriteLine($"2. ogrencinin cinsiyeti: {sinif[1].Cinsiyet}\n");

Console.WriteLine($"3. ogrenci adi-soyadi: {sinif[2].AdiSoyadi}");
Console.WriteLine($"3. ogrencinin yasi: {sinif[2].Yas}");
Console.WriteLine($"3. ogrencinin cinsiyeti: {sinif[2].Cinsiyet}\n");

Console.WriteLine($"4. ogrenci adi-soyadi: {sinif[3].AdiSoyadi}");
Console.WriteLine($"4. ogrencinin yasi: {sinif[3].Yas}");
Console.WriteLine($"4. ogrencinin cinsiyeti: {sinif[3].Cinsiyet}\n");

Console.WriteLine($"5. ogrenci adi-soyadi: {sinif[4].AdiSoyadi}");
Console.WriteLine($"5. ogrencinin yasi: {sinif[4].Yas}");
Console.WriteLine($"5. ogrencinin cinsiyeti: {sinif[4].Cinsiyet}");




// string tiptir. [] ile string in array oldugunu ifade ederiz, tanimlariz. haftaninGunleri bir degiskendir. new string[7] ifadesi ile haftaninGunlerinin 7 elemanli bir dizi oldugu soylenir. 
string[] haftaninGunleri = new string[7];

Araba[] showroomArabalari = new Araba[100];

Palet[] paletDepo = new Palet[1000];

Palet kucukPaletDepo = new Palet();

ArabaYolcuKapasitesi[] tesla = new ArabaYolcuKapasitesi[5];

ArabaYolcuKapasitesi[] volvo = new ArabaYolcuKapasitesi[5];

ArabaYolcuKapasitesi[] porsche911Carrera = new ArabaYolcuKapasitesi[2];


int sayi = 1;
decimal fiyat = 13.90m;
double sarj = 6.5;
string adiSoyadi = "Bora Saglam";



