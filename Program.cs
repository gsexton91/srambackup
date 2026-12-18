using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Microsoft.Win32;

namespace SRAMBackup
{
    static class LogWriter
    {
        public static string logFileName = "log.txt";
        public static void LogWrite(string logMessage)
        {
            try
            {
                using (StreamWriter w = File.AppendText(Program.dateFolder + logFileName))
                {
                    DateTime currentTime = DateTime.Now;
                    w.WriteLine("[ " + currentTime.ToString("hh-mm-ss-tt") + " ]   " + logMessage);
                }
            }
            catch (Exception)
            { }
        }
        public static void LogConsole(string logMessage)
        {
            try
            {
                using (StreamWriter w = File.AppendText(Program.dateFolder + logFileName))
                {
                    DateTime currentTime = DateTime.Now;
                    w.WriteLine("[ " + currentTime.ToString("hh-mm-ss-tt") + " ]   " + logMessage);
                    Console.WriteLine(logMessage);
                }
            }
            catch (Exception)
            { }
        }
    }

    class Program
    {
        public static ushort FlibHndl;
        public static string topPath = "C:\\SRAMBackup\\";
        public static string dateFolder;
        public static List<String> files = new List<String>();
        public static short divNumber;
        public static int sramNum;
        public static string sramName;
        public static int sramSize;
        static void Main(string[] args)
        {
            Program program = new Program();
            RegistrySettings regset = new RegistrySettings();
            DateTime localDate = DateTime.Now;
            regset.Allocate_Handle();
            Console.WriteLine("Handle: " + FlibHndl);
            program.ReadSRAMInfo();
            program.PrintSRAMInfo();
            if (args.Length != 0)
            {
                if (args[0] == "n")
                {
                    program.PrintSRAMInfo();
                    program.FreeHandle();
                    Environment.Exit(0);
                }
                else
                {
                    topPath = args[0].Replace(@"\", "\\");
                }
            }
            try
            {
                dateFolder = String.Format(topPath + "{0}\\", localDate.ToString("MM-dd-yyyy_hh-mm-ss-tt"));
                Directory.CreateDirectory(dateFolder);
                LogWriter.LogWrite("Handle: " + FlibHndl);

                LogWriter.LogWrite("SRAM Number: " + sramNum);
                LogWriter.LogWrite("SRAM Name: " + sramName);
                LogWriter.LogWrite("SRAM size (bytes): " + sramSize);
                LogWriter.LogWrite("SRAM File split: " + divNumber);
                LogWriter.LogWrite("Files to write: " + files[0] + " " + files[1] + " " + files[2] + " " + files[3] + " " + files[4] + " " + files[5]);
                string[] strArray = files[0].Split('.');
                string suffix = strArray[1];
                if (suffix == "FDB")
                    program.GetSRAMHSSB();
                if (suffix != "FDB")
                    program.GetSRAMEth();
                program.FreeHandle();
                LogWriter.LogConsole("Exiting...");
                Console.WriteLine("See log file for more details");
            }
            catch (Exception ex)
            {
                LogWriter.LogConsole("Error" + ex);
                Console.WriteLine("See log file for more details");
            }
        }
        public void PrintSRAMInfo()
        {
            Console.WriteLine("SRAM Number: {0}", sramNum);
            Console.WriteLine("SRAM Name: {0}", sramName);
            Console.WriteLine("SRAM size (bytes): {0}", sramSize);
            Console.WriteLine("SRAM File split: {0}", divNumber);
            Console.Write("Files to write: ");
            foreach (string file in files)
                Console.Write(file + "  ");
            Console.WriteLine();

        }
        public void GetHandleHSSB()
        {
            short ret;
            ret = Focas1.cnc_allclibhndl(out FlibHndl);
            if (ret != Focas1.EW_OK)
            {
                switch (ret)
                {
                    case -1:
                        LogWriter.LogConsole("Error: " + ret);
                        LogWriter.LogConsole("Initialization between MMC function and CNC/PMC is in progress");
                        LogWriter.LogConsole("Retry this function until the initialization completes.");
                        break;
                    case -8:
                        LogWriter.LogConsole("Error: " + ret);
                        LogWriter.LogConsole("Acquiring of handle has failed. ");
                        LogWriter.LogConsole("Acquiring of handle has failed. ");
                        break;
                    case -9:
                        LogWriter.LogConsole("Error: " + ret);
                        LogWriter.LogConsole("Communication error on HSSB");
                        LogWriter.LogConsole("Check the power supply of CNC, HSSB I/F board, HSSB connection cable.");
                        break;
                    default:
                        LogWriter.LogConsole("Something went wrong");
                        throw new Exception("Failed to allocate handle");
                }
                LogWriter.LogWrite("Aquired handle, Return code: " + ret);
            }
        }
        public void FreeHandle()
        {
            short ret;
            ret = Focas1.cnc_freelibhndl(FlibHndl);
            LogWriter.LogConsole("Freed handle, Return code: " + ret);
        }
        public void ReadSRAMInfo()
        {
            short ret;
            Focas1.ODBSINFO prg = new Focas1.ODBSINFO();
            ret = Focas1.cnc_getsraminfo(FlibHndl, prg);
            if (ret == (short)Focas1.focas_ret.EW_FUNC)
                throw new Exception("Unavailable");
            if (ret != Focas1.EW_OK)
            {
                Console.WriteLine("ERROR: {0}", ret);
                throw new Exception("Got Invalid Data");
            }
            var filelist = new List<string> { prg.info.info1.fname1, prg.info.info1.fname2, prg.info.info1.fname3, prg.info.info1.fname4, prg.info.info1.fname5, prg.info.info1.fname6,
            prg.info.info2.fname1, prg.info.info2.fname2, prg.info.info2.fname3, prg.info.info2.fname4, prg.info.info2.fname5, prg.info.info2.fname6};
            foreach (string fname in filelist)
            {
                files.Add(fname);
            }
            sramName = prg.info.info1.sramname;
            sramNum = prg.sramnum;
            sramSize = prg.info.info1.sramsize;
            divNumber = prg.info.info1.divnumber;
        }
        public void GetSRAMStart()
        {
            short ret;
            ret = Focas1.cnc_sramgetstart(FlibHndl, sramName);
            if (ret != Focas1.EW_OK)
            {
                switch (ret)
                {
                    case 1:
                        LogWriter.LogConsole("Error: " + ret);
                        LogWriter.LogConsole("Unavailable");
                        break;
                    case -1:
                        LogWriter.LogConsole("Error: " + ret);
                        LogWriter.LogConsole("Busy");
                        break;
                    case 5:
                        LogWriter.LogConsole("Error: " + ret);
                        LogWriter.LogConsole("The S-RAM data of specified name(name) does not exist.");
                        break;
                    case 13:
                        LogWriter.LogConsole("Error: " + ret);
                        LogWriter.LogConsole("CNC is not in \"Emergency\" state.");
                        break;
                    case 17:
                        LogWriter.LogConsole("Error: " + ret);
                        LogWriter.LogConsole("Specified S-RAM data cannot be read because the data is protected.");
                        break;
                    default:
                        LogWriter.LogConsole("Something went wrong");
                        throw new Exception("Failed to start backup");
                }
            }
            else
                LogWriter.LogConsole("Starting backup of SRAM " + sramName);
        }
        public void GetSRAMEth()
        {
            GetSRAMStart();
            short ret;
            int length = sramSize/divNumber;
            short status;
            int i = 0;
            int k = 0;
            string filePath = dateFolder + files[i];
            byte[] data = new byte[sramSize];
            BinaryWriter binFile = new BinaryWriter(File.Open(filePath, FileMode.Create));
            //byte[] realBytes = new byte[length];
            try
            {
                do
                {
                    //length = sramSize / divNumber;
                    ret = Focas1.cnc_sramget(FlibHndl, out status, data, ref length);
                    float percent = (((float)sramSize - (float)length) / (float)sramSize) * 100;
                    Console.Write(String.Format("\rBackup up SRAM {0:0.00} % ...    ", percent));
                    //LogWriter.LogConsole("Attempting connection. " + k + ". Return code: " + ret);
                    Thread.Sleep(1500);
                    
                    if (ret != (short)Focas1.focas_ret.EW_BUFFER && null != data)
                    {
                        binFile.Write(data, k, length);
                        LogWriter.LogWrite("Wrote file " + files[i] + " of size " + length + " bytes");
                        //LogWriter.LogConsole("Status: " + status);
                        k++;
                    }
                } while (status != 0);
                LogWriter.LogConsole("Status: " + status);
                Console.Write("100%");
            Console.WriteLine();
            }
            catch (Exception e)
            {
                LogWriter.LogConsole("closing application...");
                LogWriter.LogConsole("Error" + e);
                Console.WriteLine("See log file for more details");
            }
            Focas1.cnc_sramgetend(FlibHndl);
        }
        public void GetSRAMHSSB()
        {
            GetSRAMStart();
            short ret;
            int length = sramSize / divNumber;
            short status;
            int i = 0;
            string filePath;
            try
            {
                do
                {
                    filePath = Program.dateFolder + files[i];
                    BinaryWriter binFile = new BinaryWriter(File.Open(filePath, FileMode.Create));
                    byte[] data = new byte[length];
                    int percent = 100 / divNumber * i;
                    Console.Write(percent + "% ... ");
                    ret = Focas1.cnc_sramget(FlibHndl, out status, data, ref length);
                    if (ret != Focas1.EW_OK)
                    {
                        switch (ret)
                        {
                            case 1:
                                LogWriter.LogConsole("Error: " + ret);
                                LogWriter.LogConsole("Unavailable or cnc_sramgetstart function has not been executed");
                                break;
                            case 2:
                                LogWriter.LogConsole("Error: " + ret);
                                LogWriter.LogConsole("Number of data(length) is wrong. (The value of 0 or less was specified).");
                                break;
                            case 10:
                                LogWriter.LogConsole("Buffer empty/full");
                                LogWriter.LogConsole("Retry because the buffer is empty.");
                                break;
                            case 13:
                                LogWriter.LogConsole("Error: " + ret);
                                LogWriter.LogConsole("CNC is not in \"Emergency\" state.");
                                break;
                            default:
                                LogWriter.LogConsole("Something went wrong");
                                throw new Exception("Failed backing up");
                        }
                    }
                    if (null != binFile)
                    {
                        binFile.Write(data);
                        LogWriter.LogWrite("Wrote file " + files[i] + " of size " + length + " bytes");
                        LogWriter.LogWrite("Status: " + status);
                        i++;
                    }
                } while (status != 0);
                Console.Write("100%");
                Console.WriteLine();
            }
            catch (Exception e)
            {
                Console.WriteLine("closing application...");
                Console.WriteLine(e);
            }
            Focas1.cnc_sramgetend(FlibHndl);
        }

    }
    public class RegistrySettings
    {
        private Type code = typeof(Focas1.focas_ret);
        public static string ConfiguredApp { get; set; } = "Designer";
        public bool Metric { get; set; }
        public int glbConverter;
        public double GetMacroVariable(short varNum)
        {
            Focas1.ODBM c = new Focas1.ODBM();
            int num = (int)Focas1.cnc_rdmacro(SRAMBackup.Program.FlibHndl, varNum, (short)10, c);
            return (double)c.mcr_val * Math.Pow(10.0, (double)(-1 * (int)c.dec_val));
        }
        private static RegistryKey OpenIt(RegistryKey b, string s, bool writable = true)
        {
            RegistryKey registryKey = b.OpenSubKey(s, writable);
            if (registryKey == null & writable)
                registryKey = b.CreateSubKey(s);
            return registryKey;
        }
        public static string GetSetting(string setting, RegistryKey root = null)
        {
            RegistryKey b1 = OpenIt(root ?? (RegistrySettings.ConfiguredApp == "CNC" ? Registry.LocalMachine : Registry.CurrentUser), "SOFTWARE", false);
            if (b1 == null)
                return (string)null;
            RegistryKey b2 = RegistrySettings.OpenIt(b1, "Northwood", false);
            if (b2 == null)
                return (string)null;
            RegistryKey registryKey = RegistrySettings.OpenIt(b2, RegistrySettings.ConfiguredApp, false);
            string str = (string)null;
            if (registryKey != null)
                str = registryKey.GetValue(setting) as string;
            return str;
        }
        public bool Allocate_Handle()
        {
            string configuredApp = RegistrySettings.ConfiguredApp;
            RegistrySettings.ConfiguredApp = "CNC";
            string setting = RegistrySettings.GetSetting("CNCIP", (RegistryKey)null);
            RegistrySettings.ConfiguredApp = configuredApp;
            ushort port = 8193;
            if (setting != null && setting.Contains(":"))
            {
                string[] strArray = setting.Split(':');
                setting = strArray[0];
                port = ushort.Parse(strArray[1]);
                Console.WriteLine("{0}:{1}", setting, port);
            }
            int num1 = !string.IsNullOrEmpty(setting) ? (int)Focas1.cnc_allclibhndl3((object)setting, port, 10, out Program.FlibHndl) : (int)Focas1.cnc_allclibhndl(out Program.FlibHndl);
            if (num1 != 0)
                throw new Exception("During cnc_allcilibhndl the following error was returned: " + Enum.GetName(this.code, (object)num1).ToString() + " UNABLE TO CONNECT TO CNC.");
            int num2 = 1;
            if (Convert.ToInt32(this.GetMacroVariable((short)4006)) == 20)
            {
                this.Metric = false;
                this.glbConverter = 10000;
                return num2 != 0;
            }
            this.Metric = true;
            this.glbConverter = 1000;
            return num2 != 0;
        }
    }
}
