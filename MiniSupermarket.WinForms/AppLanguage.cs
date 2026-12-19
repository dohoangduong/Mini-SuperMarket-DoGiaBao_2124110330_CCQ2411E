namespace MiniSupermarket.WinForms
{
    public interface ILocalizableForm
    {
        void ApplyLanguage();
    }

    public static class AppLanguage
    {
        public static bool IsEnglish { get; private set; }

        public static event Action? LanguageChanged;

        public static void SetLanguage(bool isEnglish)
        {
            if (IsEnglish == isEnglish) return;
            IsEnglish = isEnglish;
            LanguageChanged?.Invoke();
        }

        public static void Toggle() => SetLanguage(!IsEnglish);

        public static string TranslateRole(string? role)
        {
            string normalized = (role ?? string.Empty).Trim().ToUpperInvariant();
            return normalized switch
            {
                "ADMIN" => IsEnglish ? "Manager" : "Quản lý",
                "CASHIER" => IsEnglish ? "Cashier" : "Thu ngân",
                "WAREHOUSE" => IsEnglish ? "Warehouse Staff" : "Thủ kho",
                _ => IsEnglish ? "Staff" : "Nhân viên"
            };
        }

        public static string T(string key)
        {
            if (IsEnglish && En.TryGetValue(key, out string? enVal)) return enVal;
            if (Vi.TryGetValue(key, out string? viVal)) return viVal;
            return key;
        }

        private static readonly Dictionary<string, string> Vi = new()
        {
            // Common
            ["app.brand"] = "SIÊU THỊ MINI",
            ["app.tagline"] = "Hệ thống quản lý bán lẻ & kho hàng",
            ["app.short_tagline"] = "Bán lẻ & Kho hàng",
            ["app.title"] = "Siêu thị Mini — Quản lý Bán lẻ",
            ["common.add"] = "Thêm mới",
            ["common.update"] = "Cập nhật",
            ["common.delete"] = "Xóa",
            ["common.refresh"] = "Làm mới",
            ["common.clear"] = "Nhập mới",
            ["common.search"] = "Tìm kiếm",
            ["common.all"] = "Tất cả nhóm hàng",
            ["common.notice"] = "Thông báo",
            ["common.warning"] = "Lưu ý",
            ["common.confirm"] = "Xác nhận",
            ["common.error"] = "Không thể thực hiện",
            ["common.currency"] = "đ",
            ["common.none"] = "Chưa có dữ liệu",

            // Friendly Errors (Zero IT jargon)
            ["err.connection"] = "Không thể kết nối đến hệ thống cửa hàng.",
            ["err.invalid_credentials"] = "Tên đăng nhập hoặc mật khẩu không đúng.",
            ["err.missing_credentials"] = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.",
            ["err.denied"] = "Bạn không có quyền thực hiện thao tác này.",
            ["err.session_expired"] = "Phiên làm việc đã hết hạn. Vui lòng đăng nhập lại.",
            ["err.unexpected"] = "Hệ thống tạm thời gián đoạn. Vui lòng thử lại sau.",
            ["err.unsupported_role"] = "Tài khoản này chưa được phân công vai trò hợp lệ.",

            // Login
            ["login.window_title"] = "Đăng nhập — Siêu thị Mini",
            ["login.bullet1"] = "Tính tiền nhanh tại quầy",
            ["login.bullet2"] = "Kiểm soát tồn kho tức thì",
            ["login.bullet3"] = "Chăm sóc khách hàng thân thiết",
            ["login.heading"] = "Đăng nhập ca làm việc",
            ["login.subheading"] = "Nhập thông tin tài khoản nhân viên để bắt đầu",
            ["login.username"] = "Tên đăng nhập",
            ["login.username_placeholder"] = "Nhập tên đăng nhập...",
            ["login.password"] = "Mật khẩu",
            ["login.password_placeholder"] = "Nhập mật khẩu...",
            ["login.submit"] = "Đăng nhập",
            ["login.signing_in"] = "Đang đăng nhập...",

            // Shell / Navigation
            ["nav.sales"] = "Bán hàng",
            ["nav.products"] = "Sản phẩm",
            ["nav.categories"] = "Nhóm hàng",
            ["nav.customers"] = "Khách hàng",
            ["nav.staff"] = "Nhân viên",
            ["nav.reports"] = "Báo cáo",
            ["nav.logout"] = "Đăng xuất",
            ["nav.logout_confirm"] = "Bạn có chắc chắn muốn kết thúc ca làm việc và đăng xuất?",

            // Sales (FormPOS)
            ["sales.barcode_title"] = "Quét mã vạch hoặc tìm nhanh sản phẩm",
            ["sales.barcode_placeholder"] = "Quét mã vạch (F2) rồi nhấn Enter...",
            ["sales.quick_search_placeholder"] = "Tìm sản phẩm theo tên hoặc mã vạch...",
            ["sales.catalog_title"] = "Danh sách sản phẩm tại cửa hàng",
            ["sales.catalog_hint"] = "Bấm nút '+ Thêm' hoặc nhấp đúp vào món để đưa vào hóa đơn",
            ["sales.add_btn"] = "+ Thêm",
            ["sales.invoice_title"] = "Hóa đơn bán hàng",
            ["sales.customer_label"] = "Khách hàng thân thiết (F3)",
            ["sales.customer_placeholder"] = "Nhập số điện thoại rồi nhấn Enter...",
            ["sales.walkin"] = "Khách vãng lai",
            ["sales.total_label"] = "Tổng thanh toán",
            ["sales.cash_label"] = "Tiền khách đưa",
            ["sales.cash_placeholder"] = "Nhập số tiền khách đưa...",
            ["sales.exact_cash"] = "Vừa đủ",
            ["sales.change_label"] = "Tiền thối lại",
            ["sales.short_label"] = "Còn thiếu",
            ["sales.checkout"] = "Thanh toán (F9)",
            ["sales.clear_cart"] = "Hủy giỏ (Esc)",
            ["sales.col_code"] = "Mã",
            ["sales.col_barcode"] = "Mã vạch",
            ["sales.col_name"] = "Tên sản phẩm",
            ["sales.col_price"] = "Đơn giá",
            ["sales.col_stock"] = "Tồn",
            ["sales.col_qty"] = "SL",
            ["sales.col_total"] = "Thành tiền",
            ["sales.empty_cart"] = "Chưa có sản phẩm nào trong hóa đơn.",
            ["sales.insufficient_cash"] = "Số tiền khách đưa chưa đủ để thanh toán.",
            ["sales.invalid_qty"] = "Số lượng phải lớn hơn 0.",
            ["sales.out_of_stock"] = "Sản phẩm '{0}' chỉ còn {1} trong kho.",
            ["sales.not_found"] = "Không tìm thấy sản phẩm với mã vừa nhập.",
            ["sales.clear_confirm"] = "Bạn có chắc muốn xóa toàn bộ sản phẩm trong hóa đơn hiện tại?",
            ["sales.success"] = "Thanh toán thành công!\nMã hóa đơn: {0}\nTổng tiền: {1} đ\nTiền thừa: {2} đ",
            ["sales.points_fmt"] = "{0} • Hạng {1} • {2} điểm",
            ["sales.items_count"] = "{0} món",

            // Products
            ["prod.title"] = "Quản lý sản phẩm",
            ["prod.search_placeholder"] = "Tìm theo tên sản phẩm hoặc mã vạch...",
            ["prod.detail_title"] = "Thông tin sản phẩm",
            ["prod.id"] = "Mã sản phẩm",
            ["prod.barcode"] = "Mã vạch",
            ["prod.name"] = "Tên sản phẩm",
            ["prod.price"] = "Đơn giá (đ)",
            ["prod.stock"] = "Số lượng tồn kho",
            ["prod.category"] = "Nhóm hàng",
            ["prod.validate_required"] = "Vui lòng nhập đầy đủ mã vạch và tên sản phẩm.",
            ["prod.validate_category"] = "Vui lòng chọn nhóm hàng cho sản phẩm.",
            ["prod.select_edit"] = "Vui lòng chọn sản phẩm cần cập nhật trên danh sách.",
            ["prod.select_delete"] = "Vui lòng chọn sản phẩm cần xóa trên danh sách.",
            ["prod.confirm_delete"] = "Bạn có chắc muốn xóa sản phẩm '{0}'?",
            ["prod.added"] = "Đã thêm sản phẩm mới thành công.",
            ["prod.updated"] = "Đã cập nhật thông tin sản phẩm.",
            ["prod.deleted"] = "Đã xóa sản phẩm khỏi danh mục.",

            // Categories
            ["cat.title"] = "Quản lý nhóm hàng",
            ["cat.search_placeholder"] = "Tìm kiếm theo tên nhóm hàng...",
            ["cat.detail_title"] = "Chi tiết nhóm hàng",
            ["cat.id"] = "Mã nhóm",
            ["cat.name"] = "Tên nhóm hàng",
            ["cat.desc"] = "Mô tả ngắn",
            ["cat.validate_name"] = "Vui lòng nhập tên nhóm hàng.",
            ["cat.select_edit"] = "Vui lòng chọn nhóm hàng cần cập nhật.",
            ["cat.select_delete"] = "Vui lòng chọn nhóm hàng cần xóa.",
            ["cat.confirm_delete"] = "Bạn có chắc muốn xóa nhóm hàng '{0}'?",
            ["cat.added"] = "Đã thêm nhóm hàng mới thành công.",
            ["cat.updated"] = "Đã cập nhật nhóm hàng thành công.",
            ["cat.deleted"] = "Đã xóa nhóm hàng thành công.",
            ["cat.add_failed"] = "Không thể thêm nhóm hàng. Vui lòng kiểm tra lại tên nhóm hàng.",

            // Customers
            ["cust.title"] = "Khách hàng thân thiết",
            ["cust.search_placeholder"] = "Tìm theo tên khách hàng hoặc số điện thoại...",
            ["cust.detail_title"] = "Hồ sơ khách hàng",
            ["cust.id"] = "Mã khách hàng",
            ["cust.name"] = "Họ và tên",
            ["cust.phone"] = "Số điện thoại",
            ["cust.points"] = "Điểm tích lũy",
            ["cust.rank"] = "Hạng thành viên",
            ["cust.address"] = "Địa chỉ",
            ["cust.select_edit"] = "Vui lòng chọn khách hàng cần cập nhật.",
            ["cust.select_delete"] = "Vui lòng chọn khách hàng cần xóa.",
            ["cust.confirm_delete"] = "Bạn có chắc muốn xóa hồ sơ khách hàng '{0}'?",
            ["cust.added"] = "Đã thêm khách hàng mới thành công.",
            ["cust.updated"] = "Đã cập nhật hồ sơ khách hàng.",
            ["cust.deleted"] = "Đã xóa hồ sơ khách hàng.",
            ["cust.add_failed"] = "Không thể thêm khách hàng. Vui lòng kiểm tra lại thông tin hoặc số điện thoại.",
            ["cust.update_failed"] = "Không thể cập nhật thông tin khách hàng.",

            // Staff (FormUserManagement)
            ["staff.title"] = "Quản lý nhân viên",
            ["staff.detail_title"] = "Thông tin tài khoản nhân viên",
            ["staff.id"] = "Mã nhân viên",
            ["staff.username"] = "Tên đăng nhập",
            ["staff.password"] = "Mật khẩu (khi tạo mới)",
            ["staff.fullname"] = "Họ và tên",
            ["staff.role"] = "Vai trò",
            ["staff.status"] = "Trạng thái",
            ["staff.active"] = "Đang làm việc",
            ["staff.locked"] = "Đã khóa",
            ["staff.reset_pass"] = "Đặt lại mật khẩu",
            ["staff.toggle_lock"] = "Khóa / Mở khóa",
            ["staff.validate_required"] = "Vui lòng nhập đầy đủ tên đăng nhập, mật khẩu và họ tên.",
            ["staff.select_one"] = "Vui lòng chọn một nhân viên trên danh sách.",
            ["staff.added"] = "Đã tạo tài khoản nhân viên mới thành công.",
            ["staff.reset_confirm"] = "Đặt lại mật khẩu của nhân viên '{0}' về mặc định (123456)?",
            ["staff.reset_done"] = "Đã đặt lại mật khẩu về mặc định (123456).",
            ["staff.self_lock"] = "Không thể tự khóa tài khoản đang đăng nhập.",
            ["staff.lock_confirm"] = "Thay đổi trạng thái khóa / mở khóa cho nhân viên '{0}'?",
            ["staff.lock_done"] = "Đã cập nhật trạng thái tài khoản nhân viên.",

            // Daily Report (FormQuickReport)
            ["rep.title"] = "Báo cáo bán hàng theo ngày",
            ["rep.subtitle"] = "Tổng hợp nhanh tình hình doanh thu và sản phẩm nổi bật tại cửa hàng",
            ["rep.date_label"] = "Ngày báo cáo",
            ["rep.today"] = "Hôm nay",
            ["rep.yesterday"] = "Hôm qua",
            ["rep.view"] = "Xem báo cáo",
            ["rep.total_orders"] = "Tổng số hóa đơn",
            ["rep.total_orders_sub"] = "Hóa đơn đã thanh toán trong ngày",
            ["rep.total_revenue"] = "Doanh thu trong ngày",
            ["rep.total_revenue_sub"] = "Tổng tiền thu về tại quầy",
            ["rep.best_seller"] = "Sản phẩm bán chạy nhất",
            ["rep.best_seller_sub"] = "Mặt hàng có lượt mua cao nhất",
            ["rep.orders_unit"] = "hóa đơn",
            ["rep.summary_title"] = "Tóm tắt ca bán hàng trong ngày",
            ["rep.sum_date"] = "Ngày đang xem",
            ["rep.sum_status"] = "Tình trạng doanh số",
            ["rep.sum_status_ok"] = "Có phát sinh giao dịch",
            ["rep.sum_status_empty"] = "Chưa có hóa đơn trong ngày",
            ["rep.sum_avg"] = "Giá trị trung bình / hóa đơn",
            ["rep.sum_orders"] = "Số hóa đơn hoàn tất",
            ["rep.sum_best"] = "Mặt hàng dẫn đầu",
            ["rep.guide_title"] = "Ghi chú kiểm soát cuối ca",
            ["rep.guide_1"] = "Đối chiếu tổng doanh thu trong ngày với tiền mặt thực tế tại ngăn kéo thu ngân.",
            ["rep.guide_2"] = "Kiểm tra lại lượng tồn kho của sản phẩm bán chạy nhất để kịp thời nhập hàng bổ sung.",
            ["rep.guide_3"] = "Bấm nhanh 'Hôm nay' hoặc 'Hôm qua' để so sánh sức mua giữa hai ngày gần nhất.",
            ["rep.guide_4"] = "Dữ liệu được cập nhật tức thì ngay sau mỗi hóa đơn thanh toán tại quầy."
        };

        private static readonly Dictionary<string, string> En = new()
        {
            // Common
            ["app.brand"] = "MINI SUPERMARKET",
            ["app.tagline"] = "Retail & Inventory Management",
            ["app.short_tagline"] = "Retail & Inventory",
            ["app.title"] = "Mini Supermarket — Retail Management",
            ["common.add"] = "Add New",
            ["common.update"] = "Update",
            ["common.delete"] = "Delete",
            ["common.refresh"] = "Refresh",
            ["common.clear"] = "Clear",
            ["common.search"] = "Search",
            ["common.all"] = "All Categories",
            ["common.notice"] = "Notice",
            ["common.warning"] = "Attention",
            ["common.confirm"] = "Confirm",
            ["common.error"] = "Action Failed",
            ["common.currency"] = "đ",
            ["common.none"] = "No data",

            // Friendly Errors
            ["err.connection"] = "Unable to connect to the store system.",
            ["err.invalid_credentials"] = "Incorrect username or password.",
            ["err.missing_credentials"] = "Please enter both username and password.",
            ["err.denied"] = "You do not have permission to perform this action.",
            ["err.session_expired"] = "Your shift session has expired. Please sign in again.",
            ["err.unexpected"] = "The store system is temporarily unavailable. Please try again.",
            ["err.unsupported_role"] = "This account does not have a valid store role assigned.",

            // Login
            ["login.window_title"] = "Sign In — Mini Supermarket",
            ["login.bullet1"] = "Fast counter checkout",
            ["login.bullet2"] = "Real-time inventory control",
            ["login.bullet3"] = "Loyalty customer care",
            ["login.heading"] = "Shift Sign In",
            ["login.subheading"] = "Enter your staff credentials to start your shift",
            ["login.username"] = "Username",
            ["login.username_placeholder"] = "Enter username...",
            ["login.password"] = "Password",
            ["login.password_placeholder"] = "Enter password...",
            ["login.submit"] = "Sign In",
            ["login.signing_in"] = "Signing in...",

            // Shell / Navigation
            ["nav.sales"] = "Sales",
            ["nav.products"] = "Products",
            ["nav.categories"] = "Categories",
            ["nav.customers"] = "Customers",
            ["nav.staff"] = "Staff",
            ["nav.reports"] = "Reports",
            ["nav.logout"] = "Sign Out",
            ["nav.logout_confirm"] = "Are you sure you want to end your shift and sign out?",

            // Sales
            ["sales.barcode_title"] = "Scan barcode or quick search",
            ["sales.barcode_placeholder"] = "Scan barcode (F2) and press Enter...",
            ["sales.quick_search_placeholder"] = "Search products by name or barcode...",
            ["sales.catalog_title"] = "Store Product Catalog",
            ["sales.catalog_hint"] = "Click '+ Add' or double-click an item to add it to the bill",
            ["sales.add_btn"] = "+ Add",
            ["sales.invoice_title"] = "Sales Receipt",
            ["sales.customer_label"] = "Loyalty Customer (F3)",
            ["sales.customer_placeholder"] = "Enter phone number and press Enter...",
            ["sales.walkin"] = "Walk-in Customer",
            ["sales.total_label"] = "Total Due",
            ["sales.cash_label"] = "Cash Received",
            ["sales.cash_placeholder"] = "Enter cash amount...",
            ["sales.exact_cash"] = "Exact",
            ["sales.change_label"] = "Change Due",
            ["sales.short_label"] = "Remaining",
            ["sales.checkout"] = "Checkout (F9)",
            ["sales.clear_cart"] = "Clear Bill (Esc)",
            ["sales.col_code"] = "ID",
            ["sales.col_barcode"] = "Barcode",
            ["sales.col_name"] = "Product Name",
            ["sales.col_price"] = "Unit Price",
            ["sales.col_stock"] = "Stock",
            ["sales.col_qty"] = "Qty",
            ["sales.col_total"] = "Subtotal",
            ["sales.empty_cart"] = "No items in the current bill.",
            ["sales.insufficient_cash"] = "Cash received is less than the total amount.",
            ["sales.invalid_qty"] = "Quantity must be greater than 0.",
            ["sales.out_of_stock"] = "Only {1} unit(s) of '{0}' left in stock.",
            ["sales.not_found"] = "No product found for that barcode.",
            ["sales.clear_confirm"] = "Clear all items from the current bill?",
            ["sales.success"] = "Payment completed!\nReceipt #: {0}\nTotal: {1} đ\nChange: {2} đ",
            ["sales.points_fmt"] = "{0} • {1} • {2} pts",
            ["sales.items_count"] = "{0} item(s)",

            // Products
            ["prod.title"] = "Product Management",
            ["prod.search_placeholder"] = "Search by product name or barcode...",
            ["prod.detail_title"] = "Product Details",
            ["prod.id"] = "Product Code",
            ["prod.barcode"] = "Barcode",
            ["prod.name"] = "Product Name",
            ["prod.price"] = "Unit Price (đ)",
            ["prod.stock"] = "Stock Quantity",
            ["prod.category"] = "Category",
            ["prod.validate_required"] = "Please enter both barcode and product name.",
            ["prod.validate_category"] = "Please select a category.",
            ["prod.select_edit"] = "Please select a product to update.",
            ["prod.select_delete"] = "Please select a product to delete.",
            ["prod.confirm_delete"] = "Are you sure you want to delete '{0}'?",
            ["prod.added"] = "Product added successfully.",
            ["prod.updated"] = "Product updated successfully.",
            ["prod.deleted"] = "Product deleted successfully.",

            // Categories
            ["cat.title"] = "Category Management",
            ["cat.search_placeholder"] = "Search by category name...",
            ["cat.detail_title"] = "Category Details",
            ["cat.id"] = "Category Code",
            ["cat.name"] = "Category Name",
            ["cat.desc"] = "Description",
            ["cat.validate_name"] = "Please enter a category name.",
            ["cat.select_edit"] = "Please select a category to update.",
            ["cat.select_delete"] = "Please select a category to delete.",
            ["cat.confirm_delete"] = "Are you sure you want to delete category '{0}'?",
            ["cat.added"] = "Category added successfully.",
            ["cat.updated"] = "Category updated successfully.",
            ["cat.deleted"] = "Category deleted successfully.",
            ["cat.add_failed"] = "Could not add category. Please check the name.",

            // Customers
            ["cust.title"] = "Loyalty Customers",
            ["cust.search_placeholder"] = "Search by customer name or phone...",
            ["cust.detail_title"] = "Customer Profile",
            ["cust.id"] = "Customer Code",
            ["cust.name"] = "Full Name",
            ["cust.phone"] = "Phone Number",
            ["cust.points"] = "Reward Points",
            ["cust.rank"] = "Membership Tier",
            ["cust.address"] = "Address",
            ["cust.select_edit"] = "Please select a customer to update.",
            ["cust.select_delete"] = "Please select a customer to delete.",
            ["cust.confirm_delete"] = "Are you sure you want to delete customer '{0}'?",
            ["cust.added"] = "Customer added successfully.",
            ["cust.updated"] = "Customer updated successfully.",
            ["cust.deleted"] = "Customer deleted successfully.",
            ["cust.add_failed"] = "Could not add customer. Please check the details or phone number.",
            ["cust.update_failed"] = "Could not update customer details.",

            // Staff
            ["staff.title"] = "Staff Management",
            ["staff.detail_title"] = "Staff Account Details",
            ["staff.id"] = "Staff Code",
            ["staff.username"] = "Username",
            ["staff.password"] = "Password (for new account)",
            ["staff.fullname"] = "Full Name",
            ["staff.role"] = "Role",
            ["staff.status"] = "Status",
            ["staff.active"] = "Active",
            ["staff.locked"] = "Locked",
            ["staff.reset_pass"] = "Reset Password",
            ["staff.toggle_lock"] = "Lock / Unlock",
            ["staff.validate_required"] = "Please enter username, password, and full name.",
            ["staff.select_one"] = "Please select a staff member from the list.",
            ["staff.added"] = "Staff account created successfully.",
            ["staff.reset_confirm"] = "Reset password for '{0}' to default (123456)?",
            ["staff.reset_done"] = "Password has been reset to default (123456).",
            ["staff.self_lock"] = "You cannot lock your own active account.",
            ["staff.lock_confirm"] = "Toggle lock status for '{0}'?",
            ["staff.lock_done"] = "Staff account status updated.",

            // Daily Report
            ["rep.title"] = "Daily Sales Report",
            ["rep.subtitle"] = "Quick overview of store revenue and top-selling items",
            ["rep.date_label"] = "Report Date",
            ["rep.today"] = "Today",
            ["rep.yesterday"] = "Yesterday",
            ["rep.view"] = "View Report",
            ["rep.total_orders"] = "Total Receipts",
            ["rep.total_orders_sub"] = "Completed orders for the day",
            ["rep.total_revenue"] = "Daily Revenue",
            ["rep.total_revenue_sub"] = "Total sales collected at counter",
            ["rep.best_seller"] = "Best-Selling Product",
            ["rep.best_seller_sub"] = "Highest-volume item of the day",
            ["rep.orders_unit"] = "orders",
            ["rep.summary_title"] = "Daily Shift Summary",
            ["rep.sum_date"] = "Selected Date",
            ["rep.sum_status"] = "Sales Activity",
            ["rep.sum_status_ok"] = "Active sales recorded",
            ["rep.sum_status_empty"] = "No receipts recorded yet",
            ["rep.sum_avg"] = "Average Receipt Value",
            ["rep.sum_orders"] = "Completed Receipts",
            ["rep.sum_best"] = "Top-Selling Item",
            ["rep.guide_title"] = "End-of-Shift Checklist",
            ["rep.guide_1"] = "Reconcile daily total revenue with physical cash in the register drawer.",
            ["rep.guide_2"] = "Review stock levels for the best-selling product to plan restocking.",
            ["rep.guide_3"] = "Use 'Today' or 'Yesterday' quick buttons to compare recent daily sales.",
            ["rep.guide_4"] = "Totals refresh immediately after every completed checkout at the counter."
        };
    }
}
