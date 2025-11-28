using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Config;
using AIDI.Model.Databases.PushNotification;
using AIDI.Model.Systems.PushNotifications;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace AIDI.Core.PushNotifications
{
    public interface IPushNotificationService
    {
        public ResponsePushNotificationModel SendOne(string sendBy, string token, string title, string message, MetaDataPushNotificationModel data, bool mutableContent = true, bool contentAvailable = false, string priority = "high");

        public ResponsePushNotificationModel SendOne2(string sendBy, string userId, string token, string title, string message, MetaDataPushNotificationModel data, bool mutableContent = true, bool contentAvailable = false, string priority = "high");

        public List<ResponsePushNotificationModel> SendMulti(string sendBy, string[] tokens, string title, string message, MetaDataPushNotificationModel data, bool mutableContent = true, bool contentAvailable = false, string priority = "high");

        public List<ResponsePushNotificationModel> SendMulti2(string sendBy, List<PushNotificationModel> userPushNotifications, string title, string message, MetaDataPushNotificationModel data, bool mutableContent = true, bool contentAvailable = false, string priority = "high");
    }

    public class PushNotificationService : IPushNotificationService
    {
        private IAppSettings _appsettings;
        private IAIDIContext _cds22Context;

        public PushNotificationService(IAppSettings appSettings, IAIDIContext cds22Context)
        {
            _appsettings = appSettings;
            _cds22Context = cds22Context;
        }

        public ResponsePushNotificationModel SendOne(string sendBy, string token, string title, string message, MetaDataPushNotificationModel data, bool mutableContent = true, bool contentAvailable = false, string priority = "high")
        {

            return SendItem(sendBy, token, title, message, data, mutableContent, contentAvailable, priority);
        }

        public ResponsePushNotificationModel SendOne2(string sendBy, string userId, string token, string title, string message, MetaDataPushNotificationModel data, bool mutableContent = true, bool contentAvailable = false, string priority = "high")
        {

            return SendItem2(sendBy, userId, token, title, message, data, mutableContent, contentAvailable, priority);
        }

        public List<ResponsePushNotificationModel> SendMulti(string sendBy, string[] tokens, string title, string message, MetaDataPushNotificationModel data, bool mutableContent = true, bool contentAvailable = false, string priority = "high")
        {
            tokens = tokens.Distinct().ToArray();

            List<ResponsePushNotificationModel> responsePushNotificationServiceModels = new List<ResponsePushNotificationModel>();

            int max = 1000;

            int time = tokens.Length / max;

            if (time <= 0)
            {
                time = 1;
            }

            if (tokens.Length % max > 0)
            {
                time += 1;
            }

            string[] _tokens = null;

            for (int i = 0; i <= time; i++)
            {
                _tokens = tokens.Skip(i * max).Take(max).ToArray();

                if (_tokens.Length > 0)
                {
                    for (int m = 0; m < _tokens.Length; m++)
                    {
                        responsePushNotificationServiceModels.Add(SendItem(sendBy, _tokens[m], title, message, data, mutableContent, contentAvailable, priority));
                    }
                }
            }

            return responsePushNotificationServiceModels;
        }

        public List<ResponsePushNotificationModel> SendMulti2(string sendBy, List<PushNotificationModel> userPushNotifications, string title, string message, MetaDataPushNotificationModel data, bool mutableContent = true, bool contentAvailable = false, string priority = "high")
        {
            List<ResponsePushNotificationModel> responsePushNotificationServiceModels = new List<ResponsePushNotificationModel>();

            List<string> userIds = userPushNotifications.GroupBy(p => p.UserID).Select(p => p.Key).ToList();

            int max = 1000;
            int time = 0;
            List<string> tokens = null;
            string[] _tokens = null;

            for (int m = 0; m < userIds.Count; m++)
            {
                tokens = userPushNotifications.Where(p => p.UserID == userIds[m]).Select(p => p.Auth).Distinct().ToList();

                time = tokens.Count / max;

                if (time <= 0)
                {
                    time = 1;
                }

                if (tokens.Count % max > 0)
                {
                    time += 1;
                }

                for (int i = 0; i <= time; i++)
                {
                    _tokens = tokens.Skip(i * max).Take(max).ToArray();

                    if (_tokens.Length > 0)
                    {
                        for (int n = 0; n < _tokens.Length; n++)
                        {
                            responsePushNotificationServiceModels.Add(SendItem2(sendBy, userIds[m], _tokens[n], title, message, data, mutableContent, contentAvailable, priority));
                        }
                    }
                }
            }

            return responsePushNotificationServiceModels;
        }

        private ResponsePushNotificationModel SendMultiItem(string sendBy, string[] tokens, string title, string message, MetaDataPushNotificationModel data, bool mutableContent = true, bool contentAvailable = false, string priority = "high")
        {
            ResponsePushNotificationModel responsePushNotificationServiceModel = new ResponsePushNotificationModel();

            try
            {
                WebRequest webRequest = WebRequest.Create(ConfigConstants.ALIAS_LOG_SERVER_ERROR);

                webRequest.Method = "POST";

                webRequest.Headers.Add(string.Format("Authorization: key={0}", _appsettings.ServerKeyPushNotificationFCM));

                webRequest.ContentType = "application/json";

                var payload = new
                {
                    foreground = true,
                    registration_ids = tokens,
                    priority = priority,
                    content_available = contentAvailable,
                    mutable_content = mutableContent,
                    notification = new
                    {
                        title = title,
                        body = message,
                        sound = true
                    },
                    data = data
                };

                string bodyJSON = JsonConvert.SerializeObject(payload).ToString();

                byte[] bytes = Encoding.UTF8.GetBytes(bodyJSON);

                webRequest.ContentLength = bytes.Length;

                using (Stream stream = webRequest.GetRequestStream())
                {
                    stream.Write(bytes, 0, bytes.Length);

                    using (WebResponse webResponse = webRequest.GetResponse())
                    {
                        using (Stream streamResponse = webResponse.GetResponseStream())
                        {
                            if (streamResponse != null)
                            {
                                using (StreamReader streamReader = new StreamReader(streamResponse))
                                {
                                    string response = streamReader.ReadToEnd();

                                    if (!string.IsNullOrEmpty(response))
                                    {
                                        try
                                        {
                                            responsePushNotificationServiceModel = JsonConvert.DeserializeObject<ResponsePushNotificationModel>(response);

                                            if (responsePushNotificationServiceModel == null)
                                            {
                                                responsePushNotificationServiceModel = new ResponsePushNotificationModel();

                                                responsePushNotificationServiceModel.Status = -4;

                                                responsePushNotificationServiceModel.Message = "No parse response";

                                            }
                                            else if (responsePushNotificationServiceModel.Failure != 0)
                                            {
                                                responsePushNotificationServiceModel.Status = -5;

                                                responsePushNotificationServiceModel.Message = responsePushNotificationServiceModel.Message ?? "Failure";
                                            }
                                            else
                                            {
                                                responsePushNotificationServiceModel.Status = 0;

                                                responsePushNotificationServiceModel.Message = "Success";
                                            }
                                        }
                                        catch { }

                                        return responsePushNotificationServiceModel;
                                    }
                                    else
                                    {
                                        responsePushNotificationServiceModel.Status = -3;

                                        responsePushNotificationServiceModel.Message = "No response";

                                        return responsePushNotificationServiceModel;
                                    }
                                }
                            }
                            else
                            {
                                responsePushNotificationServiceModel.Status = -2;

                                responsePushNotificationServiceModel.Message = "No response";

                                return responsePushNotificationServiceModel;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                responsePushNotificationServiceModel.Status = -1;

                responsePushNotificationServiceModel.Message = ex.Message;

                return responsePushNotificationServiceModel;
            }
        }

        private ResponsePushNotificationModel SendMultiItem2(string sendBy, string userId, string[] tokens, string title, string message, MetaDataPushNotificationModel data, bool mutableContent = true, bool contentAvailable = false, string priority = "high")
        {
            ResponsePushNotificationModel responsePushNotificationServiceModel = new ResponsePushNotificationModel();

            try
            {
                WebRequest webRequest = WebRequest.Create(ConfigConstants.ALIAS_LOG_SERVER_ERROR);

                webRequest.Method = "POST";

                webRequest.Headers.Add(string.Format("Authorization: key={0}", _appsettings.ServerKeyPushNotificationFCM));

                webRequest.ContentType = "application/json";

                var payload = new
                {
                    foreground = true,
                    registration_ids = tokens,
                    priority = priority,
                    content_available = contentAvailable,
                    mutable_content = mutableContent,
                    notification = new
                    {
                        title = title,
                        body = message,
                        sound = true
                    },
                    data = data
                };

                string bodyJSON = JsonConvert.SerializeObject(payload).ToString();

                byte[] bytes = Encoding.UTF8.GetBytes(bodyJSON);

                webRequest.ContentLength = bytes.Length;

                using (Stream stream = webRequest.GetRequestStream())
                {
                    stream.Write(bytes, 0, bytes.Length);

                    using (WebResponse webResponse = webRequest.GetResponse())
                    {
                        using (Stream streamResponse = webResponse.GetResponseStream())
                        {
                            if (streamResponse != null)
                            {
                                using (StreamReader streamReader = new StreamReader(streamResponse))
                                {
                                    string response = streamReader.ReadToEnd();

                                    if (!string.IsNullOrEmpty(response))
                                    {
                                        try
                                        {
                                            responsePushNotificationServiceModel = JsonConvert.DeserializeObject<ResponsePushNotificationModel>(response);

                                            if (responsePushNotificationServiceModel == null)
                                            {
                                                responsePushNotificationServiceModel = new ResponsePushNotificationModel();

                                                responsePushNotificationServiceModel.Status = -4;

                                                responsePushNotificationServiceModel.Message = "No parse response";
                                            }
                                            else if (responsePushNotificationServiceModel.Failure != 0)
                                            {
                                                responsePushNotificationServiceModel.Status = -5;

                                                responsePushNotificationServiceModel.Message = responsePushNotificationServiceModel.Message ?? "Failure";
                                            }
                                            else
                                            {
                                                responsePushNotificationServiceModel.Status = 0;

                                                responsePushNotificationServiceModel.Message = "Success";
                                            }
                                        }
                                        catch { }

                                        return responsePushNotificationServiceModel;
                                    }
                                    else
                                    {
                                        responsePushNotificationServiceModel.Status = -3;

                                        responsePushNotificationServiceModel.Message = "No response";

                                        return responsePushNotificationServiceModel;
                                    }
                                }
                            }
                            else
                            {
                                responsePushNotificationServiceModel.Status = -2;

                                responsePushNotificationServiceModel.Message = "No response";

                                return responsePushNotificationServiceModel;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                responsePushNotificationServiceModel.Status = -1;

                responsePushNotificationServiceModel.Message = ex.Message;

                return responsePushNotificationServiceModel;
            }
        }

        private ResponsePushNotificationModel SendItem(string sendBy, string token, string title, string message, MetaDataPushNotificationModel data, bool mutableContent = true, bool contentAvailable = false, string priority = "high", int countRetry = 2, ResponsePushNotificationModel responsePushNotificationServicePreviousModel = null)
        {
            if (countRetry < 0)
            {
                //try
                //{
                //    _txngContext.Execute(" INSERT INTO PushNotificationLogs(TITLE, [MESSAGE], TOKEN, ACTIONTYPE, [STATUS], ERRORMESSAGE, CREATEDDATE, CREATEDBY) VALUES (@TITLE, @MESSAGE, @TOKEN, @ACTIONTYPE, @STATUS, @ERRORMESSAGE, @CREATEDDATE, @CREATEDBY) ", new
                //    {
                //        TITLE = title,
                //        MESSAGE = message,
                //        TOKEN = token,
                //        ACTIONTYPE = 0,
                //        STATUS = 0,
                //        CREATEDDATE = DateTime.Now,
                //        CREATEDBY = sendBy,
                //        ERRORMESSAGE = responsePushNotificationServicePreviousModel != null ? responsePushNotificationServicePreviousModel.Message : "Failure"
                //    });
                //}
                //catch { }

                return responsePushNotificationServicePreviousModel;
            }

            ResponsePushNotificationModel responsePushNotificationServiceModel = new ResponsePushNotificationModel();

            try
            {
                WebRequest webRequest = WebRequest.Create(ConfigConstants.PUSH_NOTIFICATION_FCM_API);

                webRequest.Method = "POST";

                webRequest.Headers.Add(string.Format("Authorization: key={0}", _appsettings.ServerKeyPushNotificationFCM));

                webRequest.ContentType = "application/json";

                var payload = new
                {
                    foreground = true,
                    to = token,
                    priority = priority,
                    content_available = contentAvailable,
                    mutable_content = mutableContent,
                    notification = new
                    {
                        title = title,
                        body = message,
                        sound = true
                    },
                    data = data
                };

                string bodyJSON = JsonConvert.SerializeObject(payload).ToString();

                byte[] bytes = Encoding.UTF8.GetBytes(bodyJSON);

                webRequest.ContentLength = bytes.Length;

                using (Stream stream = webRequest.GetRequestStream())
                {
                    stream.Write(bytes, 0, bytes.Length);

                    using (WebResponse webResponse = webRequest.GetResponse())
                    {
                        using (Stream streamResponse = webResponse.GetResponseStream())
                        {
                            if (streamResponse != null)
                            {
                                using (StreamReader streamReader = new StreamReader(streamResponse))
                                {
                                    string response = streamReader.ReadToEnd();

                                    if (!string.IsNullOrEmpty(response))
                                    {
                                        try
                                        {
                                            responsePushNotificationServiceModel = JsonConvert.DeserializeObject<ResponsePushNotificationModel>(response);

                                            if (responsePushNotificationServiceModel == null)
                                            {
                                                responsePushNotificationServiceModel = new ResponsePushNotificationModel();

                                                responsePushNotificationServiceModel.Status = -4;

                                                responsePushNotificationServiceModel.Message = "No parse response";

                                                countRetry--;

                                                return SendItem(sendBy, token, title, message, data, mutableContent, contentAvailable, priority, countRetry, responsePushNotificationServiceModel);
                                            }
                                            else if (responsePushNotificationServiceModel.Failure != 0)
                                            {
                                                responsePushNotificationServiceModel.Status = -5;

                                                responsePushNotificationServiceModel.Message = responsePushNotificationServiceModel.Message ?? "Failure";

                                                countRetry--;

                                                return SendItem(sendBy, token, title, message, data, mutableContent, contentAvailable, priority, countRetry, responsePushNotificationServiceModel);
                                            }
                                            else
                                            {
                                                responsePushNotificationServiceModel.Status = 0;

                                                responsePushNotificationServiceModel.Message = "Success";

                                                //try
                                                //{
                                                //    _txngContext.Execute(" INSERT INTO PushNotificationLogs(TITLE, [MESSAGE], TOKEN, ACTIONTYPE, [STATUS], CREATEDDATE, CREATEDBY) VALUES (@TITLE, @MESSAGE, @TOKEN, @ACTIONTYPE, @STATUS, @CREATEDDATE, @CREATEDBY) ", new
                                                //    {
                                                //        TITLE = title,
                                                //        MESSAGE = message,
                                                //        TOKEN = string.Join(";", token),
                                                //        ACTIONTYPE = 0,
                                                //        STATUS = 1,
                                                //        CREATEDDATE = DateTime.Now,
                                                //        CREATEDBY = sendBy
                                                //    });
                                                //}
                                                //catch { }
                                            }
                                        }
                                        catch { }

                                        return responsePushNotificationServiceModel;
                                    }
                                    else
                                    {
                                        responsePushNotificationServiceModel.Status = -3;

                                        responsePushNotificationServiceModel.Message = "No response";

                                        countRetry--;

                                        return SendItem(sendBy, token, title, message, data, mutableContent, contentAvailable, priority, countRetry, responsePushNotificationServiceModel);
                                    }
                                }
                            }
                            else
                            {
                                responsePushNotificationServiceModel.Status = -2;

                                responsePushNotificationServiceModel.Message = "No response";

                                countRetry--;

                                return SendItem(sendBy, token, title, message, data, mutableContent, contentAvailable, priority, countRetry, responsePushNotificationServiceModel);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                responsePushNotificationServiceModel.Status = -1;

                responsePushNotificationServiceModel.Message = ex.Message;

                try
                {
                    //_txngContext.Execute(" INSERT INTO PushNotificationLogs(TITLE, [MESSAGE], TOKEN, ACTIONTYPE, [STATUS], ERRORMESSAGE, CREATEDDATE, CREATEDBY) VALUES (@TITLE, @MESSAGE, @TOKEN, @ACTIONTYPE, @STATUS, @ERRORMESSAGE, @CREATEDDATE, @CREATEDBY) ", new
                    //{
                    //    TITLE = title,
                    //    MESSAGE = message,
                    //    TOKEN = token,
                    //    ACTIONTYPE = 0,
                    //    STATUS = 0,
                    //    CREATEDDATE = DateTime.Now,
                    //    CREATEDBY = sendBy,
                    //    ERRORMESSAGE = responsePushNotificationServiceModel != null ? responsePushNotificationServiceModel.Message : "Failure"
                    //});
                }
                catch { }

                return responsePushNotificationServiceModel;
            }
        }

        private ResponsePushNotificationModel SendItem2(string sendBy, string userId, string token, string title, string message, MetaDataPushNotificationModel data, bool mutableContent = true, bool contentAvailable = false, string priority = "high", int countRetry = 2, ResponsePushNotificationModel responsePushNotificationServicePreviousModel = null)
        {
            if (countRetry < 0)
            {
                try
                {
                    //_txngContext.Execute(" INSERT INTO PushNotificationLogs(TITLE, [MESSAGE], TOKEN, ACTIONTYPE, [STATUS], ERRORMESSAGE, USERID, CREATEDDATE, CREATEDBY) VALUES (@TITLE, @MESSAGE, @TOKEN, @ACTIONTYPE, @STATUS, @ERRORMESSAGE, @USERID, @CREATEDDATE, @CREATEDBY) ", new
                    //{
                    //    TITLE = title,
                    //    MESSAGE = message,
                    //    TOKEN = token,
                    //    ACTIONTYPE = 0,
                    //    STATUS = 0,
                    //    CREATEDDATE = DateTime.Now,
                    //    CREATEDBY = sendBy,
                    //    ERRORMESSAGE = responsePushNotificationServicePreviousModel != null ? responsePushNotificationServicePreviousModel.Message : "Failure",
                    //    USERID = userId
                    //});
                }
                catch { }

                return responsePushNotificationServicePreviousModel;
            }

            ResponsePushNotificationModel responsePushNotificationServiceModel = new ResponsePushNotificationModel();

            try
            {
                WebRequest webRequest = WebRequest.Create(ConfigConstants.PUSH_NOTIFICATION_FCM_API);

                webRequest.Method = "POST";

                webRequest.Headers.Add(string.Format("Authorization: key={0}", _appsettings.ServerKeyPushNotificationFCM));

                webRequest.ContentType = "application/json";

                var payload = new
                {
                    foreground = true,
                    to = token,
                    priority = priority,
                    content_available = contentAvailable,
                    mutable_content = mutableContent,
                    notification = new
                    {
                        title = title,
                        body = message,
                        sound = true
                    },
                    data = data
                };

                string bodyJSON = JsonConvert.SerializeObject(payload).ToString();

                byte[] bytes = Encoding.UTF8.GetBytes(bodyJSON);

                webRequest.ContentLength = bytes.Length;

                using (Stream stream = webRequest.GetRequestStream())
                {
                    stream.Write(bytes, 0, bytes.Length);

                    using (WebResponse webResponse = webRequest.GetResponse())
                    {
                        using (Stream streamResponse = webResponse.GetResponseStream())
                        {
                            if (streamResponse != null)
                            {
                                using (StreamReader streamReader = new StreamReader(streamResponse))
                                {
                                    string response = streamReader.ReadToEnd();

                                    if (!string.IsNullOrEmpty(response))
                                    {
                                        try
                                        {
                                            responsePushNotificationServiceModel = JsonConvert.DeserializeObject<ResponsePushNotificationModel>(response);

                                            if (responsePushNotificationServiceModel == null)
                                            {
                                                responsePushNotificationServiceModel = new ResponsePushNotificationModel();

                                                responsePushNotificationServiceModel.Status = -4;

                                                responsePushNotificationServiceModel.Message = "No parse response";

                                                countRetry--;

                                                return SendItem(sendBy, token, title, message, data, mutableContent, contentAvailable, priority, countRetry, responsePushNotificationServiceModel);
                                            }
                                            else if (responsePushNotificationServiceModel.Failure != 0)
                                            {
                                                responsePushNotificationServiceModel.Status = -5;

                                                responsePushNotificationServiceModel.Message = responsePushNotificationServiceModel.Message ?? "Failure";

                                                countRetry--;

                                                return SendItem(sendBy, token, title, message, data, mutableContent, contentAvailable, priority, countRetry, responsePushNotificationServiceModel);
                                            }
                                            else
                                            {
                                                responsePushNotificationServiceModel.Status = 0;

                                                responsePushNotificationServiceModel.Message = "Success";

                                                //try
                                                //{
                                                //    _txngContext.Execute(" INSERT INTO PushNotificationLogs(TITLE, [MESSAGE], TOKEN, ACTIONTYPE, [STATUS], USERID, CREATEDDATE, CREATEDBY) VALUES (@TITLE, @MESSAGE, @TOKEN, @ACTIONTYPE, @STATUS, @USERID, @CREATEDDATE, @CREATEDBY) ", new
                                                //    {
                                                //        TITLE = title,
                                                //        MESSAGE = message,
                                                //        TOKEN = string.Join(";", token),
                                                //        ACTIONTYPE = 0,
                                                //        STATUS = 1,
                                                //        CREATEDDATE = DateTime.Now,
                                                //        CREATEDBY = sendBy,
                                                //        USERID = userId
                                                //    });
                                                //}
                                                //catch { }
                                            }
                                        }
                                        catch { }

                                        return responsePushNotificationServiceModel;
                                    }
                                    else
                                    {
                                        responsePushNotificationServiceModel.Status = -3;

                                        responsePushNotificationServiceModel.Message = "No response";

                                        countRetry--;

                                        return SendItem(sendBy, token, title, message, data, mutableContent, contentAvailable, priority, countRetry, responsePushNotificationServiceModel);
                                    }
                                }
                            }
                            else
                            {
                                responsePushNotificationServiceModel.Status = -2;

                                responsePushNotificationServiceModel.Message = "No response";

                                countRetry--;

                                return SendItem(sendBy, token, title, message, data, mutableContent, contentAvailable, priority, countRetry, responsePushNotificationServiceModel);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                responsePushNotificationServiceModel.Status = -1;

                responsePushNotificationServiceModel.Message = ex.Message;

                //try
                //{
                //    _txngContext.Execute(" INSERT INTO PushNotificationLogs(TITLE, [MESSAGE], TOKEN, ACTIONTYPE, [STATUS], ERRORMESSAGE, USERID, CREATEDDATE, CREATEDBY) VALUES (@TITLE, @MESSAGE, @TOKEN, @ACTIONTYPE, @STATUS, @ERRORMESSAGE, @USERID, @CREATEDDATE, @CREATEDBY) ", new
                //    {
                //        TITLE = title,
                //        MESSAGE = message,
                //        TOKEN = token,
                //        ACTIONTYPE = 0,
                //        STATUS = 0,
                //        CREATEDDATE = DateTime.Now,
                //        CREATEDBY = sendBy,
                //        ERRORMESSAGE = responsePushNotificationServiceModel != null ? responsePushNotificationServiceModel.Message : "Failure",
                //        USERID = userId
                //    });
                //}
                //catch { }

                return responsePushNotificationServiceModel;
            }
        }
    }
}
