using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Define
{
    public class LogActionConstants
    {
        public static string AliasType = "_";

        public static string GenerateType(string function, string action)
        {
            return function + AliasType + action;
        }

        public static class Content
        {
            public class FileGlobal
            {
                public static string Delete(string userId, string pathFile)
                {
                    return $"Tài khoản {userId} xóa tệp tin {pathFile}";
                }
            }

            public class Monument
            {
                public static string Delete(string userId, string id)
                {
                    return $"Tài khoản {userId} xóa hồ sơ di tích {id}";
                }

                public static string Update(string userId, string id)
                {
                    return $"Tài khoản {userId} cập nhật hồ sơ di tích {id}";
                }

                public static string Create(string userId, string id)
                {
                    return $"Tài khoản {userId} tạo hồ sơ di tích {id}";
                }

                public static string Verify(string userId, string id)
                {
                    return $"Tài khoản {userId} duyệt hồ sơ di tích {id}";
                }

                public static string Refuse(string userId, string id)
                {
                    return $"Tài khoản {userId} từ chối duyệt hồ sơ di tích {id}";
                }

                public static string Request(string userId, string id)
                {
                    return $"Tài khoản {userId} yêu cầu phê duyệt hồ sơ di tích {id}";
                }
            }

            public class Task
            {
                public static string Abort(string userId, string id)
                {
                    return $"Tài khoản {userId} hủy công việc {id}";
                }

                public static string Create(string userId, string id)
                {
                    return $"Tài khoản {userId} tạo công việc {id}";
                }

                public static string Delete(string userId, string id)
                {
                    return $"Tài khoản {userId} xóa công việc {id}";
                }

                public static string Update(string userId, string id)
                {
                    return $"Tài khoản {userId} cập nhật công việc {id}";
                }
            }

            public class Calendar
            {
                public static string Accept(string userId, string id)
                {
                    return $"Tài khoản {userId} đồng ý tham gia lịch {id}";
                }

                public static string Refuse(string userId, string id)
                {
                    return $"Tài khoản {userId} từ chối tham gia lịch {id}";
                }

                public static string Create(string userId, string id)
                {
                    return $"Tài khoản {userId} tạo lịch {id}";
                }

                public static string Delete(string userId, string id)
                {
                    return $"Tài khoản {userId} xóa lịch {id}";
                }

                public static string Update(string userId, string id)
                {
                    return $"Tài khoản {userId} cập nhật lịch {id}";
                }

                public static string Cancel(string userId, string id)
                {
                    return $"Tài khoản {userId} hủy lịch {id}";
                }

                public static string Lock(string userId, string id)
                {
                    return $"Tài khoản {userId} khóa lịch {id}";
                }

                public static string CancelUndo(string userId, string id)
                {
                    return $"Tài khoản {userId} hoàn tác lịch bị hủy {id}";
                }
            }

            public class File
            {
                public static string CopyFile(string userId, string idOriginal, string id)
                {
                    return $"Tài khoản {userId} sao chép File {idOriginal} thành {id}";
                }

                public static string Share(string userId, string id)
                {
                    return $"Tài khoản {userId} chia sẻ tệp tin {id}";
                }

                public static string Restore(string userId, string id)
                {
                    return $"Tài khoản {userId} khôi phục File {id}";
                }

                public static string Pin(string userId, string id)
                {
                    return $"Tài khoản {userId} ghim File {id}";
                }

                public static string Update(string userId, string id)
                {
                    return $"Tài khoản {userId} sửa File {id}";
                }

                public static string Create(string userId, string id)
                {
                    return $"Tài khoản {userId} tạo File {id}";
                }

                public static string Delete(string userId, string id)
                {
                    return $"Tài khoản {userId} xóa File {id}";
                }

                public static string Rename(string userId, string id)
                {
                    return $"Tài khoản {userId} đỏi tên File {id}";
                }

                public static string Transfer(string userId, string id)
                {
                    return $"Tài khoản {userId} di chuyển File {id}";
                }

                public static string AddFileToShareFolder(string userId, string id, string folderId)
                {
                    return $"Tài khoản {userId} thêm File {id} vào Folder share {folderId}";
                }
                public static string Trash(string userId, string id)
                {
                    return $"Tài khoản {userId} di chuyển File {id} vào thùng rác";
                }
            }

            public class Folder
            {
                public static string Transfer(string userId, string id)
                {
                    return $"Tài khoản {userId} di chuyển Folder {id}";
                }

                public static string Pin(string userId, string id)
                {
                    return $"Tài khoản {userId} ghim Folder {id}";
                }

                public static string Create(string userId, string id)
                {
                    return $"Tài khoản {userId} tạo Folder {id}";
                }

                public static string Update(string userId, string id)
                {
                    return $"Tài khoản {userId} cập nhật Folder {id}";
                }

                public static string Delete(string userId, string id)
                {
                    return $"Tài khoản {userId} xóa Folder {id}";
                }

                public static string Rename(string userId, string id)
                {
                    return $"Tài khoản {userId} đổi tên Folder {id}";
                }

                public static string Trash(string userId, string id)
                {
                    return $"Tài khoản {userId} di chuyển Folder {id} vào thùng rác";
                }
            }

            public class User
            {
                public static string ChangePassword(string userName)
                {
                    return $"Tài khoản {userName} thay đổi mật khẩu";
                }
            }

            public class  Staff
            {
                public static string Delete(string userId, string id)
                {
                    return $"Tài khoản {userId} xóa nhân viên {id}";
                }

                public static string Create(string userId, string id)
                {
                    return $"Tài khoản {userId} tạo nhân viên {id}";
                }

                public static string Update(string userId, string id)
                {
                    return $"Tài khoản {userId} sửa nhân viên {id}";
                }
            }

            public class RankingAwardTitles
            {
                public static string Create(string userId, string id)
                {
                    return $"Tài khoản {userId} tạo danh hiệu {id}";
                }

                public static string Delete(string userId, string id)
                {
                    return $"Tài khoản {userId} xóa danh hiệu {id}";
                }

                public static string Update(string userId, string id)
                {
                    return $"Tài khoản {userId} cập nhật danh hiệu {id}";
                }

                public static string ChangeStatus(string userId, string id)
                {
                    return $"Tài khoản {userId} thay đổi trạng thái danh hiệu {id}";
                }
            }

            public class Criterias
            {
                public static string ChangeStatus(string userId, string id)
                {
                    return $"Tài khoản {userId} thay đổi trạng thái tiêu chí {id}";
                }
            }

            public class Rating
            {
                public static string Create(string userId, string id)
                {
                    return $"Tài khoản {userId} đã tạo bảng xếp hạng {id}";
                }

                public static string ChangeStatus(string userId, string id)
                {
                    return $"Tài khoản {userId} thay đổi trạng thái bảng xếp hạng {id}";
                }

                public static string Update(string userId, string id)
                {
                    return $"Tài khoản {userId} cập nhật bảng xếp hạng {id}";
                }
            }

            public class SettingMaintenance
            {
                public static string Create(string userId, string id)
                {
                    return $"Tài khoản {userId} đã thiết lập phiên bảo trì {id}";
                }

                public static string Finish(string userId, string id)
                {
                    return $"Tài khoản {userId} đã kết thúc phiên bảo trì {id}";
                }

                public static string Update(string userId, string id)
                {
                    return $"Tài khoản {userId} đã cập nhật phiên bảo trì {id}";
                }
            }
        }
    }
}
