using Dms.Application.DTOs;
using Dms.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dms.Application.Services
{
    public class TipService : ITipService
    {
        private static readonly List<TipDto> _tips = new()
        {
            new TipDto
            {
                Id = "t-1",
                Title = "5 Mẹo Sử Dụng Máy Lạnh Tiết Kiệm Điện Đến 30%",
                Slug = "5-meo-su-dung-may-lanh-tiet-kiem-dien",
                ShortDescription = "Chia sẻ các thói quen sử dụng thông minh như điều chỉnh nhiệt độ chuẩn, dùng chế độ Dry/Eco và kết hợp quạt giúp hóa đơn tiền điện giảm đáng kể.",
                Content = @"
                    <p>Máy lạnh (điều hòa) là thiết bị tiêu thụ điện năng lớn hàng đầu trong các gia đình hiện nay, đặc biệt vào những tháng cao điểm. Để giảm thiểu hóa đơn tiền điện mà vẫn đảm bảo hiệu suất làm mát tối ưu, hãy áp dụng ngay 5 nguyên tắc kỹ thuật sau:</p>
                    <h4 class='mt-4 text-primary'>1. Đặt nhiệt độ phòng từ 26°C đến 28°C</h4>
                    <p>Nhiều người có thói quen đặt nhiệt độ rất thấp (18°C - 20°C) khi vừa khởi động để máy lạnh nhanh mát. Tuy nhiên, điều này khiến block máy hoạt động quá tải ở dòng điện cực đại, tiêu hao rất nhiều năng lượng. Các nghiên cứu chỉ ra rằng tăng 1°C sẽ giúp bạn tiết kiệm khoảng 7% - 10% điện năng tiêu thụ.</p>
                    <h4 class='mt-4 text-primary'>2. Sử dụng kết hợp quạt điện công suất nhỏ</h4>
                    <p>Khi bật máy lạnh kết hợp với một chiếc quạt điện quay nhẹ, luồng gió từ quạt sẽ giúp luân chuyển luồng không khí lạnh đồng đều khắp phòng nhanh hơn. Cảm giác mát mẻ sẽ đến sớm hơn mà không cần phải hạ nhiệt độ máy lạnh xuống quá sâu.</p>
                    <h4 class='mt-4 text-primary'>3. Đóng kín các khe hở cửa và tránh ánh nắng trực tiếp</h4>
                    <p>Hãy chắn ánh nắng trực tiếp chiếu vào phòng bằng rèm cửa sáng màu. Ánh nắng làm nóng phòng nhanh khiến điều hòa phải làm việc liên tục. Đảm bảo phòng được đóng kín để ngăn thất thoát hơi lạnh ra ngoài.</p>
                    <h4 class='mt-4 text-primary'>4. Không bật tắt máy lạnh liên tục</h4>
                    <p>Nhiều người nghĩ tắt máy lạnh khi phòng đủ mát và bật lại khi thấy nóng sẽ tiết kiệm điện. Thực tế, quy trình khởi động lốc máy là lúc tiêu thụ điện năng gấp 3 lần bình thường. Hãy giữ máy chạy ổn định và dùng chế độ hẹn giờ thông minh.</p>
                    <h4 class='mt-4 text-primary'>5. Vệ sinh lưới lọc bụi định kỳ 2 tuần/lần</h4>
                    <p>Tấm lưới lọc bụi bẩn làm giảm lưu lượng gió thổi qua dàn lạnh, khiến hơi lạnh không tỏa ra phòng mà ứ đọng tại dàn lạnh làm đông tuyết. Kéo theo công suất lạnh giảm và máy lạnh phải chạy gồng sức. Việc tháo lưới lọc xịt rửa cực kỳ đơn giản và nên thực hiện thường xuyên.</p>
                ",
                ImageUrl = "https://images.unsplash.com/photo-1621905251189-08b45d6a269e?auto=format&fit=crop&w=600&q=80",
                Author = "Kỹ sư DMS",
                IsActive = true,
                Created = DateTime.UtcNow.AddDays(-15)
            },
            new TipDto
            {
                Id = "t-2",
                Title = "Dấu Hiệu Nhận Biết Máy Lạnh Bị Thiếu Gas Cần Nạp Ngay",
                Slug = "dau-hieu-nhan-biet-may-lanh-bi-thieu-gas",
                ShortDescription = "Khi máy lạnh chạy liên tục nhưng không lạnh sâu, xuất hiện tuyết bám ở van ống nhỏ dàn nóng, đó là lúc bạn cần gọi kỹ thuật nạp gas tránh hỏng block máy.",
                Content = @"
                    <p>Hệ thống máy lạnh là một vòng tuần hoàn kín, về mặt lý thuyết gas làm lạnh sẽ không bị tiêu hao trong quá trình sử dụng. Tuy nhiên do rung lắc, hở rắc co hoặc oxy hóa đường ống đồng, gas có thể bị rò rỉ dẫn đến thiếu hụt gas.</p>
                    <h4 class='mt-4 text-primary'>Các dấu hiệu máy lạnh bị thiếu gas:</h4>
                    <ul>
                        <li>Máy lạnh làm lạnh rất yếu hoặc chỉ phả ra gió thường dù đã chỉnh 16°C.</li>
                        <li>Bám tuyết trắng xóa ở đầu van ống đồng nhỏ tại cục nóng ngoài trời.</li>
                        <li>Máy lạnh chạy một lúc rồi tự động ngắt và báo lỗi nhấp nháy đèn Timer.</li>
                        <li>Dòng điện hoạt động đo bằng ampe kìm thấp hơn nhiều so với dòng định mức ghi trên tem máy.</li>
                    </ul>
                    <p>Khi phát hiện các dấu hiệu trên, hãy tắt máy và liên hệ dịch vụ kiểm tra xì dàn và nạp gas bổ sung kịp thời để tránh cháy block (máy nén).</p>
                ",
                ImageUrl = "https://images.unsplash.com/photo-1581094288338-2314dddb7eed?auto=format&fit=crop&w=600&q=80",
                Author = "Tổ trưởng Kỹ thuật",
                IsActive = true,
                Created = DateTime.UtcNow.AddDays(-10)
            },
            new TipDto
            {
                Id = "t-3",
                Title = "Hướng Dẫn Tự Vệ Sinh Lưới Lọc Máy Lạnh Tại Nhà Đơn Giản",
                Slug = "huong-dan-tu-ve-sinh-luoi-loc-may-lanh",
                ShortDescription = "Chỉ với 10 phút tự tháo và xịt rửa tấm lưới lọc bụi định kỳ 2 tuần một lần, bạn sẽ giúp luồng gió thổi ra luôn sạch khuẩn và bảo vệ sức khỏe cho bé.",
                Content = @"
                    <p>Lưới lọc không khí trong dàn lạnh là chốt chặn đầu tiên giữ lại bụi bẩn, lông thú cưng và phấn hoa. Vệ sinh lưới lọc đều đặn giúp tăng hiệu suất làm lạnh lên tới 15%.</p>
                    <h4 class='mt-4 text-primary'>Quy trình 4 bước tự làm tại nhà:</h4>
                    <ol>
                        <li><strong>Ngắt nguồn điện:</strong> Ngắt cầu dao (Aptomat) của máy lạnh để đảm bảo an toàn tuyệt đối.</li>
                        <li><strong>Tháo lưới lọc:</strong> Dùng tay nhấc nhẹ nắp mặt nạ dàn lạnh lên và rút 2 tấm lưới lọc ra ngoài.</li>
                        <li><strong>Xịt rửa:</strong> Dùng vòi xịt nước rửa từ mặt sau ra mặt trước để đẩy hết bụi bẩn trôi ra ngoài. Không dùng nước nóng hoặc chà xát mạnh.</li>
                        <li><strong>Lắp lại:</strong> Phơi lưới lọc trong bóng râm cho khô ráo hoàn toàn rồi gài lại vào vị trí cũ.</li>
                    </ol>
                ",
                ImageUrl = "https://images.unsplash.com/photo-1621905252507-b354bc25edac?auto=format&fit=crop&w=600&q=80",
                Author = "Chuyên gia DMS",
                IsActive = true,
                Created = DateTime.UtcNow.AddDays(-5)
            },
            new TipDto
            {
                Id = "t-4",
                Title = "Cách Sắp Xếp Tủ Lạnh Khoa Học Giúp Thực Phẩm Luôn Tươi Ngon",
                Slug = "cach-sap-xep-tu-lanh-khoa-hoc",
                ShortDescription = "Hướng dẫn phân loại thực phẩm chín, sống, rau củ quả ở các ngăn nhiệt độ chuyên dụng để kéo dài thời gian bảo quản và khử mùi hôi tủ lạnh hiệu quả.",
                Content = @"
                    <p>Sắp xếp thực phẩm đúng cách trong tủ lạnh không chỉ giúp bảo quản đồ ăn tươi ngon lâu hơn mà còn giúp luồng khí lạnh lưu thông đều đặn, tiết kiệm điện năng tiêu thụ.</p>
                    <h4 class='mt-4 text-primary'>Nguyên tắc sắp xếp từng ngăn:</h4>
                    <ul>
                        <li><strong>Ngăn đông đá:</strong> Thịt cá tươi sống dùng dài ngày, kem và đá viên. Đóng gói kín bằng hộp bảo quản hoặc màng bọc.</li>
                        <li><strong>Ngăn mát trên cùng:</strong> Thức ăn chín còn thừa, sữa chua, bánh ngọt (nơi nhiệt độ ổn định nhất).</li>
                        <li><strong>Ngăn mát giữa:</strong> Trứng, sữa, các loại đồ uống cần làm mát nhanh.</li>
                        <li><strong>Ngăn rau củ quả riêng biệt:</strong> Duy trì độ ẩm cao giúp rau xanh không bị héo úa và nhiễm mùi thức ăn khác.</li>
                    </ul>
                ",
                ImageUrl = "https://images.unsplash.com/photo-1571175482276-5447b516ff9f?auto=format&fit=crop&w=600&q=80",
                Author = "DMS HomeCare",
                IsActive = true,
                Created = DateTime.UtcNow.AddDays(-2)
            }
        };

        public Task<IEnumerable<TipDto>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<TipDto>>(_tips.OrderByDescending(t => t.Created));
        }

        public Task<TipDto?> GetByIdOrSlugAsync(string idOrSlug)
        {
            var tip = _tips.FirstOrDefault(t => 
                t.Id.Equals(idOrSlug, StringComparison.OrdinalIgnoreCase) ||
                (t.Slug != null && t.Slug.Equals(idOrSlug, StringComparison.OrdinalIgnoreCase)) ||
                idOrSlug.Contains(t.Id));
            return Task.FromResult(tip);
        }
    }
}
