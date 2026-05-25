using System;
using System.ComponentModel.DataAnnotations;
using EnvanterYonetimi.Models;
using EnvanterYonetimi.Services;

namespace EnvanterYonetimi
{
    class Program
    {
        static void Main(string[] args)
        {
            IhaService ihaService = new IhaService();
            FuzeService fuzeService = new FuzeService();
            bool calisiyorMu = true;

            while (calisiyorMu)
            {
                Console.WriteLine("\n=================================");
                Console.WriteLine("    BAYKAR ENVANTER YÖNETİMİ     ");
                Console.WriteLine("=================================");
                Console.WriteLine("1 -> Yeni İHA Tanımla");
                Console.WriteLine("2 -> İha Envanteri Listele");
                Console.WriteLine("3 -> Yeni Fuze Tanımla");
                Console.WriteLine("4 -> Fuze Envanteri Listele");
                Console.WriteLine("0 -> Sistemden Çıkış");
                Console.Write("\nSeçiminiz: ");
                
                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        Iha yeniIha = new Iha();
                        
                        Console.WriteLine("İha Model Adı (Örn: Bayraktar TB3) :");
                        yeniIha.Model = Console.ReadLine();
                        Console.Write("Operasyonel Menzili (km): ");
                        if (int.TryParse(Console.ReadLine(), out int girilenMenzil))
                        {
                            yeniIha.Mezil = girilenMenzil;
                        }

                        yeniIha.UcusDurumu = false;
                        
                        ihaService.IhaKaydet(yeniIha);
                        break;
                    case "2":
                        var envanter = ihaService.EnvanterListele();
                        
                        Console.WriteLine("\n--- GÜNCEL İHA ENVANTER LİSTESİ ---");
                        if (envanter.Count == 0)
                        {
                            Console.WriteLine("Envanter henüz boş. Kayıtlı cihaz bulunamadı.");
                        }
                        else
                        {
                            foreach (var iha in envanter)
                            {
                                string durum = iha.UcusDurumu ? "Uçuşta" : "Hangarda";
                                Console.WriteLine($"[ID: {iha.Id}] Model: {iha.Model} | Menzil: {iha.Mezil} km | Durum: {durum}");
                            }
                        }
                        break;
                    case "3":
                        Fuze fuze = new Fuze();
                        
                        Console.WriteLine("İha Model Adı (Örn: Kemankeş) :");
                        fuze.Model = Console.ReadLine();
                        Console.Write("Operasyonel Menzili (km): ");
                        if (int.TryParse(Console.ReadLine(), out int girilenMenzill))
                        {
                            fuze.Menzil = girilenMenzill;
                        }
                        
                        fuzeService.FuzeKaydet(fuze);
                        break;
                    case "4":
                        var fuzeEnvater = fuzeService.EnvanterListele();
                        Console.WriteLine("\n--- GÜNCEL İHA ENVANTER LİSTESİ ---");
                        if (fuzeEnvater.Count == 0)
                        {
                            Console.WriteLine("Envanter henüz boş. Kayıtlı cihaz bulunamadı.");
                        }
                        else
                        {
                            foreach (var Fuze in fuzeEnvater)
                            {
                                Console.WriteLine($"[ID: {Fuze.Id}] Model: {Fuze.Model} | Menzil: {Fuze.Menzil} km");
                            }
                        }
                        break;
                    case "0":
                        Console.WriteLine("\nSistem kapatılıyor. İyi çalışmalar.");
                        calisiyorMu = false;
                        break;
                    default:
                        Console.WriteLine("\n[UYARI] Geçersiz seçim yaptınız, tekrar deneyin.");
                        break;
                }
            }
        }
    }
}

