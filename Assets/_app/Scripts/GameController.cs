using UnityEngine;
using UnityEngine.UIElements;
using System.IO;       // Cần thiết để sử dụng Path
using SQLite;         // Cần thiết để sử dụng SQLiteConnection

public class GameController : MonoBehaviour
{
    public UIDocument UIDocument;
    public string SaveFileName = "user_save.db";

    [Header("UI Attribute")]
    public TextField Name, Age, PhoneNumber;
    public Button SaveBtn, LoadBtn;

    // Định nghĩa ID cố định cho User (vì giao diện hiện tại chỉ hiển thị/thao tác trên 1 User)
    private const int UserId = 1;

    private void Start()
    {
        var root = UIDocument.rootVisualElement;
        Name = root.Q("name_textfield") as TextField;
        Age = root.Q("age_textfield") as TextField;
        PhoneNumber = root.Q("pn_textfield") as TextField;

        SaveBtn = root.Q("save_btn") as Button;
        LoadBtn = root.Q("load_btn") as Button;

        // Đăng ký sự kiện (Event) khi người dùng click vào các nút
        SaveBtn.clicked += SaveData;
        LoadBtn.clicked += LoadData;
    }

    // Hàm lấy đường dẫn đầy đủ đến file database
    private string GetDatabasePath()
    {
        return Path.Combine(Application.persistentDataPath, SaveFileName);
    }

    private void SaveData()
    {
        string dbPath = GetDatabasePath();

        using (var dbConnection = new SQLiteConnection(dbPath))
        {
            // 1. Đảm bảo bảng User đã được tạo trong database
            dbConnection.CreateTable<User>();

            // 2. Thu thập dữ liệu từ các TextField trên giao diện
            string inputName = Name.value;
            
            // Ép kiểu từ string sang int (đề phòng người dùng nhập chữ hoặc để trống)
            int.TryParse(Age.value, out int inputAge);
            int.TryParse(PhoneNumber.value, out int inputPhone);

            // 3. Kiểm tra xem User này đã tồn tại trong DB chưa
            var existingUser = dbConnection.Find<User>(UserId);

            if (existingUser == null)
            {
                // Nếu chưa có, tạo mới
                User newUser = new User
                {
                    Id = UserId,
                    Name = inputName,
                    Age = inputAge,
                    PhoneNumber = inputPhone
                };
                dbConnection.Insert(newUser);
                Debug.Log("Đã tạo mới và lưu thông tin User thành công!");
            }
            else
            {
                // Nếu đã có, cập nhật lại các giá trị mới
                existingUser.Name = inputName;
                existingUser.Age = inputAge;
                existingUser.PhoneNumber = inputPhone;

                dbConnection.Update(existingUser);
                Debug.Log("Đã cập nhật thông tin User thành công!");
            }
        }
    }

    private void LoadData()
    {
        string dbPath = GetDatabasePath();

        using (var dbConnection = new SQLiteConnection(dbPath))
        {
            dbConnection.CreateTable<User>();

            // Tìm kiếm User dựa vào Id cố định
            var user = dbConnection.Find<User>(UserId);

            if (user != null)
            {
                // Nếu tìm thấy, đổ dữ liệu từ DB ngược lại lên các ô TextField
                Name.value = user.Name;
                Age.value = user.Age.ToString();
                PhoneNumber.value = user.PhoneNumber.ToString();
                Debug.Log("Đã tải dữ liệu User lên giao diện!");
            }
            else
            {
                // Nếu không tìm thấy dữ liệu nào của User này
                Name.value = "";
                Age.value = "";
                PhoneNumber.value = "";
                Debug.LogWarning("Không tìm thấy dữ liệu User để load!");
            }
        }
    }
}