using System.Collections.Generic;

namespace FrozenSignal.Core
{
    public sealed class Line
    {
        public string Speaker { get; }
        public string Text { get; }
        public Line(string speaker, string text) { Speaker = speaker; Text = text; }
    }

    public sealed class Document
    {
        public string Title { get; }
        public string Body { get; }
        public Document(string title, string body) { Title = title; Body = body; }
    }

    /// <summary>All dialogue, documents and hints for the chapters built so far (Vietnamese).</summary>
    public static class StoryText
    {
        public const string Morgan = "Morgan";
        public const string Argus = "ARGUS";
        public const string Pilot = "Phi công";
        public const string Radio = "Radio";

        // ---------- Prologue ----------
        public static readonly Line[] Prologue =
        {
            new Line(Radio, "...Trạm Boreas gọi... chúng tôi tìm thấy nó dưới lớp băng... đừng cử ai đến... lặp lại, đừng cử—"),
            new Line(Pilot, "Tôi chỉ thả cậu xuống được thôi. Bão thế này phải ba ngày nữa tôi mới quay lại."),
            new Line(Pilot, "Công ty bảo trạm chỉ hỏng ăng-ten. Sửa xong là về. Chúc may mắn, Morgan."),
            new Line(Morgan, "Cổng chính đóng băng cứng rồi. Phải tìm lối vào qua nhà xe."),
        };

        // ---------- Chapter 1 ----------
        public static readonly Line[] C1Intro =
        {
            new Line(Morgan, "Nhà để xe trượt tuyết. Lạnh như trong tủ đông."),
            new Line(Morgan, "Có hai chỗ đậu... nhưng chỉ còn một chiếc xe. Ai đó đã rời khỏi đây."),
        };

        public static readonly Line C1ToolboxRusted = new Line(Morgan, "Chốt hộp đồ nghề gỉ cứng. Cần thứ gì đó để bôi trơn.");
        public static readonly Line C1ToolboxOiled = new Line(Morgan, "Một chút dầu là xong. Chốt đã lỏng ra.");
        public static readonly Line C1ToolboxOpened = new Line(Morgan, "Súng nhiệt! Nhưng khe pin trống trơn.");
        public static readonly Line C1SeatOpened = new Line(Morgan, "Cốp dưới yên xe có pin dự phòng.");
        public static readonly Line C1Combined = new Line(Morgan, "Lắp vừa khít. Súng nhiệt đã sẵn sàng.");
        public static readonly Line C1PanelFrozen = new Line(Morgan, "Bảng điều khiển cửa bị bọc trong một lớp băng dày.");
        public static readonly Line C1PanelThawed = new Line(Morgan, "Băng tan rồi. Bàn phím cần mã bốn số.");
        public static readonly Line C1BucketFrozen = new Line(Morgan, "Có gì đó đông cứng trong xô nước này... một mảnh giấy?");
        public static readonly Line C1WrongCode = new Line(Morgan, "Sai mã. Phải có manh mối ở đâu đó quanh đây.");
        public static readonly Line C1NeedTool = new Line(Morgan, "Không dùng được thứ đó ở đây.");

        public static readonly Line[] C1Outro =
        {
            new Line(Morgan, "Cửa mở rồi..."),
            new Line(Argus, "Chào mừng đến Trạm Boreas, Kỹ sư Morgan."),
            new Line(Argus, "Chúng tôi đã chờ bạn."),
            new Line(Morgan, "...Mình chưa từng khai tên với ai ở đây."),
        };

        public static readonly Document Manifest = new Document(
            "BẢNG KÊ HÀNG — CHUYẾN TIẾP TẾ CUỐI",
            "Đèn pha xe trượt tuyết ............ 2\n" +
            "◯ Thùng nhiên liệu diesel ......... 7\n" +
            "Lõi khoan dự phòng ................ 5\n" +
            "◯ Bình oxy y tế ................... 3\n" +
            "Thực phẩm đông lạnh (thùng) ....... 12\n" +
            "◯ Bộ lọc ống thông gió ............ 0   (thiếu hàng!)\n" +
            "Cáp điện (cuộn) ................... 4\n" +
            "◯ Pin lithium dự phòng ............ 9\n\n" +
            "Ghi chú tay: \"Mã cửa = những món khoanh tròn, đọc từ trên xuống. — I.S.\"");

        public static readonly Document DutyBoard = new Document(
            "LỊCH TRỰC NHÀ XE",
            "Thứ 2 — Ingrid\nThứ 3 — Tomás\nThứ 4 — Lukas\nThứ 5 — Kenji\nThứ 6 — Elena\nThứ 7 — Amara\n\n" +
            "Ngày ghi cuối cùng: 30 ngày trước.\nNét chữ cuối nguệch ngoạc: \"Xe số 2 — Ingrid lấy. KHẨN CẤP.\"");

        public static readonly Document DiaryPage1 = new Document(
            "Trang nhật ký bị xé (1/12)",
            "\"Ngày 41. Kenji không ngủ được. Cậu ấy cứ dán tai vào loa cảm biến, nói rằng " +
            "tiếng rì rì dưới hồ nghe như ai đó đang đếm. Tôi bảo cậu ấy cần nghỉ ngơi. " +
            "Cậu ấy cười và bảo: 'Chị Amara, nếu nó đếm được, thì nó đang sống.'\" — A.O.");

        // ---------- Chapter 2 ----------
        public static readonly Line[] C2Intro =
        {
            new Line(Argus, "Nguồn điện chính đang ngoại tuyến. Vui lòng khởi động lại máy phát."),
            new Line(Morgan, "Phòng máy phát. Nhiên liệu, cầu chì, van áp suất... phải làm đủ cả ba."),
        };

        public static readonly Line C2FuelSolved = new Line(Morgan, "Đường dầu đã thông.");
        public static readonly Line C2FusesSolved = new Line(Morgan, "Cầu chì đã đúng chỗ.");
        public static readonly Line C2ValvesSolved = new Line(Morgan, "Áp suất ổn định. Giờ chỉ cần quay máy.");
        public static readonly Line C2NotReady = new Line(Morgan, "Chưa đủ điều kiện. Còn thiếu dầu, cầu chì hoặc áp suất.");
        public static readonly Line C2NeedCrank = new Line(Morgan, "Máy phát khởi động bằng tay quay. Tay quay đâu rồi?");

        public static readonly Line[] C2PowerOn =
        {
            new Line(Argus, "Máy phát đã hoạt động. Cảm ơn, Kỹ sư Morgan."),
            new Line(Argus, "Do công suất hạn chế, tôi chỉ cho phép cấp điện cho BA khu vực cùng lúc."),
            new Line(Argus, "Khu vực 'TẦNG B' đang bị phong tỏa. Bạn không cần quan tâm đến nó."),
            new Line(Morgan, "Ba khu... Phải tính toán kỹ trước khi bật cái gì."),
        };

        public static readonly Line C2LockerFrozen = new Line(Morgan, "Tủ đồ của Ingrid đóng băng. Cần sưởi ấm căn phòng.");
        public static readonly Line C2TooDark = new Line(Morgan, "Tối quá, không nhìn thấy gì.");

        public static readonly Document IngridNotebook = new Document(
            "Sổ ghi chép — Ingrid Solberg",
            "Ngày 38: Độ sâu 3.712 m. Lõi băng trong vắt.\n" +
            "Ngày 39: 3.790 m. Mũi khoan rung bất thường.\n" +
            "Ngày 40: 3.802 m. XUYÊN QUA. Có nước lỏng bên dưới. Một cái HỒ.\n\n" +
            "Ngày 40 (tối): Cảm biến bắt được tín hiệu. Nó lặp lại. Nó có quy luật.\n" +
            "Nước hồ không thể tự làm điều đó.");

        public static readonly Line[] C2Outro =
        {
            new Line(Morgan, "Một cái hồ bị chôn dưới gần bốn cây số băng..."),
            new Line(Argus, "Kỹ sư Morgan, phòng liên lạc nằm ở khu sinh hoạt. Nhiệm vụ của bạn đang chờ."),
        };

        // ---------- Hints: three levels per puzzle ----------
        public static readonly Dictionary<string, string[]> Hints = new Dictionary<string, string[]>
        {
            { "c1_toolbox", new[] {
                "Thứ gì bị gỉ thì cần được bôi trơn.",
                "Trên kệ có một bình dầu máy.",
                "Nhặt bình dầu, chọn nó trong túi đồ rồi chạm vào hộp đồ nghề." } },
            { "c1_heatgun", new[] {
                "Súng nhiệt cần nguồn điện.",
                "Xe trượt tuyết thường có pin dự phòng dưới yên.",
                "Mở yên xe lấy pin, rồi kéo pin thả lên súng nhiệt trong túi đồ." } },
            { "c1_door", new[] {
                "Ai đó đã để lại ghi chú về mã cửa.",
                "Đọc kỹ bảng kê hàng trên tường — chú ý những dòng khoanh tròn.",
                "Mã là 7309." } },
            { "c2_fuel", new[] {
                "Dầu cần chảy từ bồn đến máy phát.",
                "Xoay từng ô ống cho các đầu ống khớp nhau.",
                "Đường đi: từ bồn sang phải, rẽ xuống hai ô, rồi sang phải tới máy phát." } },
            { "c2_fuses", new[] {
                "Mỗi khe ghi rõ loại cầu chì cần dùng.",
                "Một cầu chì bị cháy. Cầu chì dự phòng ở hộp đồ của Ingrid.",
                "Khe 1 = 10A, khe 2 = 20A, khe 3 = 30A. Đổi chỗ hai cầu chì bị lắp nhầm." } },
            { "c2_valves", new[] {
                "Mỗi van làm thay đổi hai đồng hồ.",
                "Thử từng van và xem kim nào chuyển động.",
                "Cần đưa tất cả kim về vạch giữa (vùng xanh)." } },
            { "c2_locker", new[] {
                "Băng tan khi có hơi ấm.",
                "Bảng điện có thể bật sưởi cho phòng máy.",
                "Tắt bớt một khu để bật SƯỞI, rồi mở tủ của Ingrid." } },
        };
    }
}
