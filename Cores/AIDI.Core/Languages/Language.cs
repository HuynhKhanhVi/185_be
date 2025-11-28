using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Config;
using AIDI.Model.Databases.Languages;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Languages
{
    public static class LanguageService
    {
        public static string GetHeaderLanguage(HttpRequest httpRequest)
        {
            try
            {
                string language = httpRequest.Headers[ConfigConstants.Language.TranslateKeyHeader].ToString();

                return string.IsNullOrEmpty(language) ? LanguageConstants.DefaultLanguage : language;
            }
            catch
            {
                return LanguageConstants.DefaultLanguage;
            }
        }

        public static List<string> GetListLanguage(IConfigurationSection iConfigurationSection)
        {
            List<string> languages = new List<string>();

            try
            {
                languages = (iConfigurationSection[LanguageConstants.KeyAppSettingLanguageFile] ?? "").Trim().ToLower().Split(",").Where(p => !string.IsNullOrEmpty(p)).Select(p => p.Trim()).ToList();
            }
            catch { }

            return languages;
        }

        public static string TranslateFile(string key, string language = LanguageConstants.DefaultLanguage)
        {
            try
            {
                string value = LanguageConstants.LanguageFiles[language][key];

                return value;
            }
            catch
            {
                return "";
            }
        }


        public static string TranslateDB(string key, string language = LanguageConstants.DefaultLanguage)
        {
            try
            {
                string value = LanguageConstants.LanguageDBs[language][key];

                return value;
            }
            catch
            {
                return "";
            }
        }

        public static void ConfigureFile(IConfigurationSection iConfigurationSection)
        {
            try
            {
                List<string> languages = GetListLanguage(iConfigurationSection);

                if (LanguageConstants.LanguageFiles == null)
                {
                    LanguageConstants.LanguageFiles = new Dictionary<string, Dictionary<string, string>>();
                }
                else
                {
                    LanguageConstants.LanguageFiles.Clear();
                }

                for (int i = 0; i < languages.Count; i++)
                {
                    try
                    {
                        FileStream fileStream = new FileStream(LanguageConstants.FolderLanguageFile + "/" + languages[i] + ".json", FileMode.Open);

                        using (StreamReader streamReader = new StreamReader(fileStream))
                        {
                            string json = streamReader.ReadToEnd();

                            LanguageConstants.LanguageFiles.Add(languages[i], JsonConvert.DeserializeObject<Dictionary<string, string>>(json));
                        }
                    }
                    catch { }
                }
            }
            catch { }
        }

        public static void ConfigureDB(IConfigurationSection iConfigurationSection)
        {
            try
            {
                List<string> languages = GetListLanguage(iConfigurationSection);

                if (LanguageConstants.LanguageDBs == null)
                {
                    LanguageConstants.LanguageDBs = new Dictionary<string, Dictionary<string, string>>();
                }
                else
                {
                    LanguageConstants.LanguageDBs.Clear();
                }

                ICore2Context iCore2Context = new Core2Context();

                List<LanguageModel> languageDBs = iCore2Context.Query<LanguageModel>("SELECT [Key], VN, EN FROM Languages ").ToList();

                Dictionary<string, string> languageDBFilters = new Dictionary<string, string>();

                for (int i = 0; i < languages.Count; i++)
                {
                    try
                    {
                        languageDBFilters.Clear();

                        languageDBs.ForEach(p =>
                        {
                            languageDBFilters.Add(p.Key, (p.GetType().GetProperty(languages[i].ToUpper()).GetValue(p) ?? "").ToString());
                        });

                        LanguageConstants.LanguageDBs.Add(languages[i], languageDBFilters);
                    }
                    catch { }
                }
            }
            catch { }
        }
    }
}
