using School.DAL;
using School.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.BLL
{
    public  class scoreservice
    {
        
            private readonly ScoreRepository _repo = new ScoreRepository();

          
            public async Task<List<ThongKeResult>> GetThongKeHocLuc(int classId, int subjectId)
            {
                // 1. Gọi DAL lấy điểm thô
                var listDiem = await _repo.GetScoresByClassAndSubject(classId, subjectId);
                int tongSo = listDiem.Count;

                if (tongSo == 0) return null; 

                
                int gioi = listDiem.Count(x => x >= 8.0);
                int kha = listDiem.Count(x => x >= 6.5 && x < 8.0);
                int tb = listDiem.Count(x => x >= 5.0 && x < 6.5);
                int yeu = listDiem.Count(x => x < 5.0);

                
                return new List<ThongKeResult>
            {
                new ThongKeResult { Xeploai = "Giỏi", SoLuong = gioi, Tyle = TinhPhanTram(gioi, tongSo) },
                new ThongKeResult { Xeploai = "Khá", SoLuong = kha, Tyle = TinhPhanTram(kha, tongSo) },
                new ThongKeResult { Xeploai = "Trung Bình", SoLuong = tb, Tyle = TinhPhanTram(tb, tongSo) },
                new ThongKeResult { Xeploai = "Yếu", SoLuong = yeu, Tyle = TinhPhanTram(yeu, tongSo) }
            };
            }

            // Hàm phụ tính %
            private string TinhPhanTram(int sl, int tong)
            {
                if (tong == 0) return "0%";
                return Math.Round((double)sl / tong * 100, 1) + "%";
            }

            
            public async Task SaveScore(int studentId, int subjectId, double? scoreValue)
            {
                await _repo.SaveScore(studentId, subjectId, scoreValue);
            }
       
        public async Task<List<School.BLL.StudentScoreDTO>> GetStudentListWithScores(int classId, int subjectId)
        {
            var dalData = await _repo.GetStudentListWithScores(classId, subjectId);
            return dalData.Select(x => new School.BLL.StudentScoreDTO
            {
                StudentId = x.StudentId,
                StudentName = x.FullName,
                ScoreValue = x.Diem
            }).ToList();
        }
    }
    }

