using System;

namespace ConsoleApp14
{
    public class AlarmSystem
    {
        public event Action AlarmStarted;

        public void StartAlarm()
        {
            Console.WriteLine("\n[SİSTEM] ALARM AKTİVLƏŞDİ!");
            AlarmStarted?.Invoke();
        }
    }

    public class SMSService
    {
        public void OnAlarmStarted()
        {
            Console.WriteLine("-> [SMS Service]: Sahibinə təcili SMS göndərildi.");
        }
    }

    public class SecurityService
    {
        public void OnAlarmStarted()
        {
            Console.WriteLine("-> [Security Service]: Mühafizə qrupu obyektə yönləndirildi.");
        }
    }

    public class FireDepartment
    {
        public void OnAlarmStarted()
        {
            Console.WriteLine("-> [Fire Department]: Yanğınsöndürmə briqadası yola düşdü.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            AlarmSystem alarmSystem = new AlarmSystem();
            SMSService smsService = new SMSService();
            SecurityService securityService = new SecurityService();
            FireDepartment fireDepartment = new FireDepartment();

            bool isSmsSubscribed = false;
            bool isSecuritySubscribed = false;
            bool isFireSubscribed = false;

            while (true)
            {
                Console.WriteLine("\n--- ALARM TƏHLÜKƏSİZLİK SİSTEMİ MENYUSU ---");
                Console.WriteLine($"1. SMS Service [{(isSmsSubscribed ? "Aktiv" : "Deaktiv")}]");
                Console.WriteLine($"2. Security Service [{(isSecuritySubscribed ? "Aktiv" : "Deaktiv")}]");
                Console.WriteLine($"3. Fire Department [{(isFireSubscribed ? "Aktiv" : "Deaktiv")}]");
                Console.WriteLine("4. Alarmı işə sal");
                Console.WriteLine("0. Exit");
                Console.Write("Seçim edin: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        if (!isSmsSubscribed)
                        {
                            alarmSystem.AlarmStarted += smsService.OnAlarmStarted;
                            isSmsSubscribed = true;
                            Console.WriteLine("SMS Xidmətinə abunə olundu.");
                        }
                        else
                        {
                            alarmSystem.AlarmStarted -= smsService.OnAlarmStarted;
                            isSmsSubscribed = false;
                            Console.WriteLine("SMS Xidmətindən abunəlik ləğv olundu.");
                        }
                        break;

                    case "2":
                        if (!isSecuritySubscribed)
                        {
                            alarmSystem.AlarmStarted += securityService.OnAlarmStarted;
                            isSecuritySubscribed = true;
                            Console.WriteLine("Mühafizə Xidmətinə abunə olundu.");
                        }
                        else
                        {
                            alarmSystem.AlarmStarted -= securityService.OnAlarmStarted;
                            isSecuritySubscribed = false;
                            Console.WriteLine("Mühafizə Xidmətindən abunəlik ləğv olundu.");
                        }
                        break;

                    case "3":
                        if (!isFireSubscribed)
                        {
                            alarmSystem.AlarmStarted += fireDepartment.OnAlarmStarted;
                            isFireSubscribed = true;
                            Console.WriteLine("Yanğınsöndürmə Xidmətinə abunə olundu.");
                        }
                        else
                        {
                            alarmSystem.AlarmStarted -= fireDepartment.OnAlarmStarted;
                            isFireSubscribed = false;
                            Console.WriteLine("Yanğınsöndürmə Xidmətindən abunəlik ləğv olundu.");
                        }
                        break;

                    case "4":
                        alarmSystem.StartAlarm();
                        break;

                    case "0":
                        Console.WriteLine("Proqramdan çıxılır...");
                        return;

                    default:
                        Console.WriteLine("Yanlış seçim! Yenidən cəhd edin.");
                        break;
                }
            }
        }
    }
}