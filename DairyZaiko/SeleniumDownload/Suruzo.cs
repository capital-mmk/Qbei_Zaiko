using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SeleniumDownload
{
    class Suruzo
    {
        static string Log = ConfigurationManager.AppSettings["Log"].ToString();
        public static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                //MoveToTrash("Yes");
                //Download();
                //Data_Insert();
                //<remark change to all select data 2021/02/05 Start>
                AllMoveToTrash("Yes");
                AllDownload();
                AllData_Insert();
                //</remark 2021/02/05 End>
            }
            else if (args.Length == 1)
            {
                AllMoveToTrash("Yes");
                AllDownload();
                AllData_Insert();
            }

        }


        public static void MoveToTrash(string Yes)
        {
            string path = string.Empty;
            switch (Yes)
            {
                case "Yes": path = @"C:\Qbei_Zaiko\Download\"; break;

            }

            string[] filelist = Directory.GetFiles(path);
            foreach (string file in filelist)
            {
                //string ext = Path.GetExtension(file);
                //DateTime dt = System.IO.File.GetLastWriteTime(@"C:\Qbei_Zaiko\Download\genjiten.csv");
                ////File.Move(file, @"C:\Qbei_Zaiko\Trash\" + @"\" + DateTime.Now.ToString("yyyyMMddHHmmss") + Path.GetFileName(file));
                //File.Move(file, @"C:\Qbei_Zaiko\Trash\" + @"\" + dt.ToString("yyyyMMddHHmmss") + Path.GetFileName(file));               
                //break;
                string sourcePath = Path.GetExtension(file);
                string destPath = @"C:\Qbei_Zaiko\Trash\";

                string sourceFileName = "genjiten.csv";
                DateTime dt = System.IO.File.GetLastWriteTime(@"C:\Qbei_Zaiko\Download\genjiten.csv");
                string destFileName = dt.ToString("yyyyMMddHHmmss") + "genjiten.csv";

                string fullSourcePath = Path.Combine(sourcePath, sourceFileName);
                string fullDestPath = Path.Combine(destPath, destFileName);
                //if (!Directory.Exists(destPath))
                //    Directory.CreateDirectory(destPath);
                File.Move(file, fullDestPath);
                File.SetLastWriteTime(fullDestPath, DateTime.Now);
            }
        }

        public static void AllMoveToTrash(string Yes)
        {
            try
            {
                string path = string.Empty;
                switch (Yes)
                {
                    case "Yes": path = @"C:\Qbei_Zaiko\AllDownload\"; break;

                }

                string[] filelist = Directory.GetFiles(path);
                foreach (string file in filelist)
                {
                    //string ext = Path.GetExtension(file);
                    //DateTime dt = System.IO.File.GetLastWriteTime(@"C:\Qbei_Zaiko\Download\genjiten.csv");
                    ////File.Move(file, @"C:\Qbei_Zaiko\Trash\" + @"\" + DateTime.Now.ToString("yyyyMMddHHmmss") + Path.GetFileName(file));
                    //File.Move(file, @"C:\Qbei_Zaiko\Trash\" + @"\" + dt.ToString("yyyyMMddHHmmss") + Path.GetFileName(file));
                    //break;
                    string sourcePath = Path.GetExtension(file);
                    string destPath = @"C:\Qbei_Zaiko\AllTrash\";

                    string sourceFileName = "genjiten.csv";
                    DateTime dt = System.IO.File.GetLastWriteTime(@"C:\Qbei_Zaiko\AllDownload\genjiten.csv");
                    string destFileName = dt.ToString("yyyyMMddHHmmss") + "genjiten.csv";

                    string fullSourcePath = Path.Combine(sourcePath, sourceFileName);
                    string fullDestPath = Path.Combine(destPath, destFileName);
                    //if (!Directory.Exists(destPath))
                    //    Directory.CreateDirectory(destPath);
                    File.Move(file, fullDestPath);
                    File.SetLastWriteTime(fullDestPath, DateTime.Now);
                }
                Logs("AllMoveToTrash is Complete: " + DateTime.Now);
            }
            catch (Exception ex)
            {
                Logs("AllMoveToTrash is Fail: " + ex + ":" + DateTime.Now);
                Environment.Exit(0);
            }
        }
        public static void Download()
        {
            var chromeOptions = new ChromeOptions();
            chromeOptions.AddUserProfilePreference("download.default_directory", @"C:\Qbei_Zaiko\Download\");
            chromeOptions.AddUserProfilePreference("intl.accept_languages", "nl");
            chromeOptions.AddUserProfilePreference("disable-popup-blocking", "true");
            chromeOptions.BinaryLocation = @"C:\Program Files\Google\Chrome\Application\chrome.exe";//<remark Add Logic for Chrome Path 2021/05/24 />
            var service = ChromeDriverService.CreateDefaultService(AppDomain.CurrentDomain.BaseDirectory);
            using (IWebDriver chrome = new ChromeDriver(chromeOptions))
            {
                //string url = "https://qbei-8150.suruzo.biz/login.php";<remark Close Logic of new url/>
                string url = "https://sv301.suruzo.biz/qbei-8150/login.php";
                chrome.Url = url;
                string title = chrome.Title;
                string username = "CKM2";
                chrome.FindElement(By.Name("emp_cd")).SendKeys(username);
                string password = "CKM2";
                chrome.FindElement(By.Name("password")).SendKeys(password);
                chrome.FindElement(By.XPath("/html/body/div/div[2]/form/div/input[1]")).Submit();
                url = chrome.Url.ToString();
                //chrome.Navigate().GoToUrl("https://qbei-8150.suruzo.biz/zaiko/genjiten/genjiten_control.php?job=genjitenSearch&searchType=all&entryAsoort=");<remark Close Logic of new url/>
                chrome.Navigate().GoToUrl("https://sv301.suruzo.biz/qbei-8150/zaiko/genjiten/genjiten_control.php?job=genjitenSearch&searchType=all&entryAsoort=");
                Thread.Sleep(2000);
                url = chrome.Url.ToString();
                chrome.FindElement(By.XPath("/html/body/form/table[1]/tbody/tr[5]/td[2]/input[2]")).Click();
                chrome.FindElement(By.XPath("/html/body/form/table[1]/tbody/tr[7]/td[2]/input[3]")).Click();
                Thread.Sleep(2 * 60 * 1000);
                chrome.Quit();
                //Environment.Exit(0);
            }
        }

        //public static void AllDownload()
        //{
        //    try
        //    {
        //        var chromeOptions = new ChromeOptions();
        //        chromeOptions.AddUserProfilePreference("download.default_directory", @"C:\Qbei_Zaiko\AllDownload\");
        //        chromeOptions.AddUserProfilePreference("intl.accept_languages", "nl");
        //        chromeOptions.AddUserProfilePreference("disable-popup-blocking", "true");
        //        using (IWebDriver chrome = new ChromeDriver(chromeOptions))
        //        {
        //            //string url = "https://qbei-8150.suruzo.biz/login.php";<remark Close Logic of new url/>
        //            string url = "https://sv301.suruzo.biz/qbei-8150/login.php";
        //            chrome.Url = url;
        //            string title = chrome.Title;
        //            string username = "CKM2";
        //            chrome.FindElement(By.Name("emp_cd")).SendKeys(username);
        //            string password = "CKM2";
        //            chrome.FindElement(By.Name("password")).SendKeys(username);
        //            chrome.FindElement(By.XPath("/html/body/div/div[2]/form/div/input[1]")).Submit();
        //            url = chrome.Url.ToString();
        //            //chrome.Navigate().GoToUrl("https://qbei-8150.suruzo.biz/zaiko/genjiten/genjiten_control.php?job=genjitenSearch&searchType=all&entryAsoort=");<remark Close Logic of new url/>
        //            chrome.Navigate().GoToUrl("https://sv301.suruzo.biz/qbei-8150/zaiko/genjiten/genjiten_control.php?job=genjitenSearch&searchType=all&entryAsoort="); ;
        //            Thread.Sleep(2000);
        //            url = chrome.Url.ToString();
        //            chrome.FindElement(By.XPath("/html/body/form/table[1]/tbody/tr[5]/td[2]/input[1]")).Click();
        //            chrome.FindElement(By.XPath("/html/body/form/table[1]/tbody/tr[7]/td[2]/input[3]")).Click();
        //            Thread.Sleep(3 * 60 * 1000);
        //            chrome.Quit();
        //            //Environment.Exit(0);                    
        //        }
        //        Logs("AllDownload is Complete: " + DateTime.Now);
        //    }
        //    catch(Exception ex)
        //    {
        //        Logs("AllDownload is Fail: " + ex + ":" + DateTime.Now);
        //        Environment.Exit(0);
        //    }
        //}

        public static void AllDownload()
        {
            try
            {
                var chromeOptions = new ChromeOptions();
                string downloadPath = @"C:\Qbei_Zaiko\AllDownload"; //<remark Change Logic for Download File From Chrome Error 2026/08/11 />
                chromeOptions.AddUserProfilePreference("download.default_directory", downloadPath);
                chromeOptions.AddUserProfilePreference("download.prompt_for_download", false);
                chromeOptions.AddUserProfilePreference("download.directory_upgrade", true);
                chromeOptions.AddUserProfilePreference("intl.accept_languages", "nl");
                chromeOptions.AddUserProfilePreference("disable-popup-blocking", true);
                chromeOptions.BinaryLocation = @"C:\Program Files\Google\Chrome\Application\chrome.exe";
                chromeOptions.AddArguments("-no-sandbox");


                //var chromeOptions = new ChromeOptions();
                //chromeOptions.AddUserProfilePreference("download.default_directory", @"C:\Qbei_Zaiko\AllDownload");
                //chromeOptions.AddUserProfilePreference("intl.accept_languages", "nl");
                //chromeOptions.AddUserProfilePreference("disable-popup-blocking", "true");
                //chromeOptions.BinaryLocation = @"C:\Program Files\Google\Chrome\Application\chrome.exe";//<remark Add Logic for Chrome Path 2021/05/24 />
                //chromeOptions.AddArguments("-no-sandbox");//<remark Add Logic for ChormeDriver 2021/09/02 />

                var service = ChromeDriverService.CreateDefaultService(AppDomain.CurrentDomain.BaseDirectory);
                using (IWebDriver chrome = new ChromeDriver(service, chromeOptions, TimeSpan.FromMinutes(3)))
                {
                    //string url = "https://qbei-8150.suruzo.biz/login.php";<remark Close Logic of new url/>
                    string url = "https://sv301.suruzo.biz/qbei-8150/login.php";
                    chrome.Url = url;
                    string title = chrome.Title;
                    string username = "CKM2";
                    chrome.FindElement(By.Name("emp_cd")).SendKeys(username);
                    string password = "CKM2";
                    chrome.FindElement(By.Name("password")).SendKeys(password);
                    //chrome.FindElement(By.XPath("/html/body/div/div[2]/form/div/input[1]")).Submit();//<remark Edit Logic for Login of Button 2022/03/10 />
                    chrome.FindElement(By.Id("submit")).Submit();
                    url = chrome.Url.ToString();
                    //chrome.Navigate().GoToUrl("https://qbei-8150.suruzo.biz/zaiko/genjiten/genjiten_control.php?job=genjitenSearch&searchType=all&entryAsoort=");<remark Close Logic of new url/>
                    chrome.Navigate().GoToUrl("https://sv301.suruzo.biz/qbei-8150/zaiko/genjiten/genjiten_control.php?job=genjitenSearch&searchType=all&entryAsoort="); ;
                    Thread.Sleep(2000);
                    url = chrome.Url.ToString();
                    chrome.FindElement(By.XPath("/html/body/form/table[1]/tbody/tr[5]/td[2]/input[1]")).Click();
                    chrome.FindElement(By.XPath("/html/body/form/table[1]/tbody/tr[7]/td[2]/input[3]")).Click();
                    Thread.Sleep(2 * 60 * 1000);
                    chrome.Quit();
                    //Environment.Exit(0);
                }
                Logs("AllDownload is Complete: " + DateTime.Now);
            }
            catch (Exception ex)
            {
                Logs("AllDownload is Fail: " + ex + ":" + DateTime.Now);
                Environment.Exit(0);
            }
        }

        public static void Data_Insert()
        {
            //string server = "EXCEL-PC\\EXCELDEVELOPER";
            //string database = "AdventureWorksLT2012";
            //GetConnection();
            //string SQLServerConnectionString = String.Format("Data Source = WIN-SLTEP5OTBR0\\SQLEXPRESS; Initial Catalog = Qbei_Uriage; User ID = Qbei; Password = dW7MmEtnL");
            string SQLServerConnectionString = String.Format("Data Source= 133.167.121.63, 1433;Initial Catalog=Qbei_Uriage;Persist Security Info=True;User ID=sa;Password=manager@0");


            string CSVpath = @"C:\Qbei_Zaiko\Download\"; // CSV file Path

            //string CSVFileConnectionString = String.Format("Provider=Microsoft.Jet.OLEDB.4.0;Data Source={0};;Extended Properties=\"text;HDR=Yes;FMT=Delimited;CHARSET=utf-8\";", CSVpath);
            string CSVFileConnectionString = String.Format("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=\"{0}\";Extended Properties=\"text;HDR=Yes;FMT=Delimited;CharacterSet=932;\"", CSVpath);
            var AllFiles = new DirectoryInfo(CSVpath).GetFiles("*.CSV");
            string File_Name = string.Empty;
            string Nowdate = DateTime.Now.ToString("yyyy-MM-dd");

            foreach (var file in AllFiles)
            {

                DataTable dt = new DataTable();
                using (OleDbConnection con = new OleDbConnection(CSVFileConnectionString))
                {
                    con.Open();
                    var csvQuery = string.Format("select * from [{0}]", file.Name);
                    using (OleDbDataAdapter da = new OleDbDataAdapter(csvQuery, con))
                    {
                        da.Fill(dt);
                        dt.Columns.Add("Date", typeof(DateTime)).SetOrdinal(0);
                        //string Nowdate = DateTime.Now.ToString("yyyy-MM-dd");
                        dt.AsEnumerable().ToList().ForEach(r => r["Date"] = Nowdate);
                        dt.AsEnumerable().Where(r => (r.Field<string>("拠点") == null))
                      .Select(r => r["拠点"] = "_").ToList();
                        GetDelete(Nowdate);
                    }
                }

                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(SQLServerConnectionString))
                {
                    string time = DateTime.Now.ToString();
                    bulkCopy.ColumnMappings.Add(0, "Z_Date");
                    bulkCopy.ColumnMappings.Add(1, "A_OriginalCode");
                    bulkCopy.ColumnMappings.Add(2, "B_ItemName");
                    bulkCopy.ColumnMappings.Add(3, "C_BrandName");
                    bulkCopy.ColumnMappings.Add(4, "D_JANCD");
                    bulkCopy.ColumnMappings.Add(5, "E_Color");
                    bulkCopy.ColumnMappings.Add(6, "F_Size");
                    //bulkCopy.ColumnMappings.Add(9, "G_SiteZaikoSu");
                    bulkCopy.ColumnMappings.Add(7, "G_SiteZaikoSu");//<remark Edit Logic of Chnage Columne 2020/08/04 />
                    bulkCopy.ColumnMappings.Add(10, "J_ZituZaikoSu");
                    bulkCopy.ColumnMappings.Add(11, "K_JyuZanSu");
                    bulkCopy.ColumnMappings.Add(12, "L_HatZanSu");
                    bulkCopy.ColumnMappings.Add(13, "M_SoukoName");
                    bulkCopy.ColumnMappings.Add(15, "O_KyotenZaikoSu");
                    bulkCopy.ColumnMappings.Add(16, "P_KyotenHikiateSu");
                    bulkCopy.DestinationTableName = "Z_DairyZaiko";
                    bulkCopy.BatchSize = 0;
                    bulkCopy.WriteToServer(dt);
                    bulkCopy.Close();
                }

            }
            GetUpdate(Nowdate);
        }

        //public static void AllData_Insert()
        //{
        //    try
        //    {
        //        //string server = "EXCEL-PC\\EXCELDEVELOPER";
        //        //string database = "AdventureWorksLT2012";
        //        //GetConnection();
        //        string SQLServerConnectionString = String.Format("Data Source = WIN-SLTEP5OTBR0\\SQLEXPRESS; Initial Catalog = Qbei_Uriage; User ID = Qbei; Password = dW7MmEtnL");


        //        string CSVpath = @"C:\Qbei_Zaiko\AllDownload\"; // CSV file Path

        //        //string CSVFileConnectionString = String.Format("Provider=Microsoft.Jet.OLEDB.4.0;Data Source={0};;Extended Properties=\"text;HDR=Yes;FMT=Delimited;CHARSET=utf-8\";", CSVpath);
        //        string CSVFileConnectionString = String.Format("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=\"{0}\";Extended Properties=\"text;HDR=Yes;FMT=Delimited;CharacterSet=932;\"", CSVpath);
        //        var AllFiles = new DirectoryInfo(CSVpath).GetFiles("*.CSV");
        //        string File_Name = string.Empty;
        //        string Nowdate = DateTime.Now.ToString("yyyy-MM-dd");

        //        foreach (var file in AllFiles)
        //        {

        //            DataTable dt = new DataTable();
        //            DataTable db;
        //            using (OleDbConnection con = new OleDbConnection(CSVFileConnectionString))
        //            {
        //                con.Open();
        //                var csvQuery = string.Format("select * from [{0}]", file.Name);
        //                using (OleDbDataAdapter da = new OleDbDataAdapter(csvQuery, con))
        //                {
        //                    da.Fill(dt);
        //                    dt.Columns.Add("Date", typeof(DateTime)).SetOrdinal(0);
        //                    //string Nowdate = DateTime.Now.ToString("yyyy-MM-dd");
        //                    dt.AsEnumerable().ToList().ForEach(r => r["Date"] = Nowdate);
        //                    //<remark change to all select data 2021/02/05 Start>
        //                    //  dt.AsEnumerable().Where(r => (r.Field<string>("拠点") == null))
        //                    //.Select(r => r["拠点"] = "_").ToList();
        //                    db = dt.Select("拠点 is not NULL").CopyToDataTable();
        //                    db = db.Select("サイト在庫数 <> '0' or 実在庫数 <> '0'").CopyToDataTable();
        //                    //</remark 2021/02/05 End>
        //                    GetDelete(Nowdate);
        //                }
        //            }

        //            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(SQLServerConnectionString))
        //            {
        //                string time = DateTime.Now.ToString();
        //                bulkCopy.ColumnMappings.Add(0, "Z_Date");
        //                bulkCopy.ColumnMappings.Add(1, "A_OriginalCode");
        //                bulkCopy.ColumnMappings.Add(2, "B_ItemName");
        //                bulkCopy.ColumnMappings.Add(3, "C_BrandName");
        //                bulkCopy.ColumnMappings.Add(4, "D_JANCD");
        //                bulkCopy.ColumnMappings.Add(5, "E_Color");
        //                bulkCopy.ColumnMappings.Add(6, "F_Size");
        //                //bulkCopy.ColumnMappings.Add(9, "G_SiteZaikoSu");
        //                bulkCopy.ColumnMappings.Add(7, "G_SiteZaikoSu");//<remark Edit Logic of Chnage Columne 2020/08/04 />
        //                bulkCopy.ColumnMappings.Add(10, "J_ZituZaikoSu");
        //                bulkCopy.ColumnMappings.Add(11, "K_JyuZanSu");
        //                bulkCopy.ColumnMappings.Add(12, "L_HatZanSu");
        //                bulkCopy.ColumnMappings.Add(13, "M_SoukoName");
        //                bulkCopy.ColumnMappings.Add(15, "O_KyotenZaikoSu");
        //                bulkCopy.ColumnMappings.Add(16, "P_KyotenHikiateSu");
        //                bulkCopy.DestinationTableName = "Z_DairyZaiko";
        //                bulkCopy.BatchSize = 0;
        //                bulkCopy.WriteToServer(db);
        //                bulkCopy.Close();
        //            }

        //        }
        //        GetUpdate(Nowdate);
        //        Logs("AllData_Insert is Complete: " + DateTime.Now);
        //    }
        //    catch(Exception ex)
        //    {
        //        Logs("AllData_Insert is Fail: "+ex+":" + DateTime.Now);
        //        Environment.Exit(0);
        //    }
        //}

        public static void AllData_Insert()
        {
            try
            {
                //string server = "EXCEL-PC\\EXCELDEVELOPER";
                //string database = "AdventureWorksLT2012";
                //GetConnection();
                //string SQLServerConnectionString = String.Format("Data Source = WIN-SLTEP5OTBR0\\SQLEXPRESS; Initial Catalog = Qbei_Uriage; User ID = Qbei; Password = dW7MmEtnL");
                string SQLServerConnectionString = String.Format("Data Source= 133.167.121.63, 1433;Initial Catalog=Qbei_Uriage;Persist Security Info=True;User ID=sa;Password=manager@0");

                string CSVpath = @"C:\Qbei_Zaiko\AllDownload\"; // CSV file Path

                //string CSVFileConnectionString = String.Format("Provider=Microsoft.Jet.OLEDB.4.0;Data Source={0};;Extended Properties=\"text;HDR=Yes;FMT=Delimited;CHARSET=utf-8\";", CSVpath);
                string CSVFileConnectionString = String.Format("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=\"{0}\";Extended Properties=\"text;HDR=Yes;FMT=Delimited;CharacterSet=932;\"", CSVpath);
                var AllFiles = new DirectoryInfo(CSVpath).GetFiles("*.CSV");
                string File_Name = string.Empty;
                //string Nowdate = DateTime.Now.ToString("yyyy-MM-dd");
                string Yesterday = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");

                foreach (var file in AllFiles)
                {

                    DataTable dt = new DataTable();
                    DataTable db;
                    using (OleDbConnection con = new OleDbConnection(CSVFileConnectionString))
                    {
                        con.Open();
                        var csvQuery = string.Format("select * from [{0}]", file.Name);
                        using (OleDbDataAdapter da = new OleDbDataAdapter(csvQuery, con))
                        {
                            da.Fill(dt);
                            dt.Columns.Add("Date", typeof(DateTime)).SetOrdinal(0);
                            //string Nowdate = DateTime.Now.ToString("yyyy-MM-dd");
                            dt.AsEnumerable().ToList().ForEach(r => r["Date"] = Yesterday);
                            //<remark change to all select data 2021/02/05 Start>
                            //  dt.AsEnumerable().Where(r => (r.Field<string>("拠点") == null))
                            //.Select(r => r["拠点"] = "_").ToList();
                            db = dt.Select("拠点 is not NULL").CopyToDataTable();
                            db = db.Select("サイト在庫数 <> '0' or 実在庫数 <> '0'").CopyToDataTable();
                            //</remark 2021/02/05 End>
                            GetDelete(Yesterday);
                        }
                    }

                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(SQLServerConnectionString))
                    {
                        string time = DateTime.Now.ToString();
                        bulkCopy.ColumnMappings.Add(0, "Z_Date");
                        bulkCopy.ColumnMappings.Add(1, "A_OriginalCode");
                        bulkCopy.ColumnMappings.Add(2, "B_ItemName");
                        bulkCopy.ColumnMappings.Add(3, "C_BrandName");
                        bulkCopy.ColumnMappings.Add(4, "D_JANCD");
                        bulkCopy.ColumnMappings.Add(5, "E_Color");
                        bulkCopy.ColumnMappings.Add(6, "F_Size");
                        //bulkCopy.ColumnMappings.Add(9, "G_SiteZaikoSu");
                        bulkCopy.ColumnMappings.Add(7, "G_SiteZaikoSu");//<remark Edit Logic of Chnage Columne 2020/08/04 />
                        bulkCopy.ColumnMappings.Add(10, "J_ZituZaikoSu");
                        bulkCopy.ColumnMappings.Add(11, "K_JyuZanSu");
                        bulkCopy.ColumnMappings.Add(12, "L_HatZanSu");
                        bulkCopy.ColumnMappings.Add(13, "M_SoukoName");
                        bulkCopy.ColumnMappings.Add(15, "O_KyotenZaikoSu");
                        bulkCopy.ColumnMappings.Add(16, "P_KyotenHikiateSu");
                        bulkCopy.DestinationTableName = "Z_DairyZaiko";
                        bulkCopy.BatchSize = 0;
                        bulkCopy.WriteToServer(db);
                        bulkCopy.Close();
                    }

                }
                GetUpdate(Yesterday);
                Logs("AllData_Insert is Complete: " + DateTime.Now);
            }
            catch (Exception ex)
            {
                Logs("AllData_Insert is Fail: " + ex + ":" + DateTime.Now);
                Environment.Exit(0);
            }
        }

        public static void GetDelete(string Nowdate)
        {

            string connetionString = null;
            //connetionString = "Data Source = WIN-SLTEP5OTBR0\\SQLEXPRESS; Initial Catalog = Qbei_Uriage; User ID = Qbei; Password = dW7MmEtnL";
            connetionString = "Data Source= 133.167.121.63, 1433;Initial Catalog=Qbei_Uriage;Persist Security Info=True;User ID=sa;Password=manager@0";
            SqlConnection connection;
            //SqlDataAdapter adapter;
            connection = new SqlConnection(connetionString);
            connection.Open();
            SqlCommand command = new SqlCommand("Z_DairyZaiko_Delete", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@Z_Date", Nowdate);
            command.ExecuteNonQuery();
            connection.Close();
        }

        public static void GetUpdate(string Nowdate)
        {

            string connetionString = null;
            //connetionString = "Data Source = WIN-SLTEP5OTBR0\\SQLEXPRESS; Initial Catalog = Qbei_Uriage; User ID = Qbei; Password = dW7MmEtnL";
            connetionString = "Data Source= 133.167.121.63, 1433;Initial Catalog=Qbei_Uriage;Persist Security Info=True;User ID=sa;Password=manager@0";
            SqlConnection connection;
            //SqlDataAdapter adapter;
            connection = new SqlConnection(connetionString);
            connection.Open();
            SqlCommand command = new SqlCommand("Z_DailyZaiko_Update", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@Z_Date", Nowdate);
            command.ExecuteNonQuery();
            connection.Close();
        }

        public static void Logs(string traceText)
        {
            StreamWriter sw = new StreamWriter(Log + "Daily-Zaiko-Log.txt", true, System.Text.Encoding.GetEncoding("Shift_Jis"));
            sw.AutoFlush = true;
            Console.SetOut(sw);
            Console.WriteLine(traceText);
            sw.Close();
            //sw.Dispose();
        }
    }
}
