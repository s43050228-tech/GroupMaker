namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        int[] seats;               // 宣告一個整數陣列，用來存放所有座號
        Random rnd = new Random(); // 宣告一個 Random 亂數物件，用來之後洗牌
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            txtTotal.Text = "";                   // 清空全班人數輸入框
            txtSize.Text = "";                    // 清空每組人數輸入框
            lstResult.Items.Clear();              // 清空 lstResult 清單
            lblSummary.Text = "共 0 組、剩餘 0 人"; // 重設統計標籤文字
            seats = null;                         // 清除陣列裡的座號紀錄
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            int n; // 宣告整數變數 n，用來存全班人數

            // 把 txtTotal 轉成整數 n，並檢查是否為大於 0 的數字
            if (int.TryParse(txtTotal.Text, out n) == false || n <= 0)
            {
                MessageBox.Show("請輸入正確的全班人數（大於 0 的整數）！"); // 跳出錯誤提示
                return; // 結束執行，不往下跑
            }

            seats = new int[n];      // 建立長度為 n 的陣列
            lstResult.Items.Clear(); // 先清空 lstResult

            // 用 for 迴圈放入 1 到 n 號，並加到 lstResult
            for (int i = 0; i < n; i++)
            {
                seats[i] = i + 1;                      // 索引 0 存 1 號，索引 1 存 2 號，以此類推
                lstResult.Items.Add(seats[i] + " 號"); // 以「○ 號」格式加到 lstResult 顯示
            }
        }

        private void btnGroup_Click(object sender, EventArgs e)
        {
            // 防呆：檢查是否還沒按「產生座號」
            if (seats == null || seats.Length == 0)
            {
                MessageBox.Show("請先產生座號！"); // 跳出提示
                return; // 結束執行
            }

            int groupSize; // 宣告整數變數，用來存每組人數

            // 把 txtSize 轉成整數，如果轉換失敗（非數字）就提示
            if (int.TryParse(txtSize.Text, out groupSize) == false)
            {
                MessageBox.Show("請輸入有效的數字！"); // 跳出提示
                return; // 結束執行
            }

            // 檢查每組人數是否小於或等於 0
            if (groupSize <= 0)
            {
                MessageBox.Show("每一組人數不可小於或等於 0"); // 跳出你指定的提示文字
                return; // 結束執行
            }

            // 防呆：檢查每組人數有沒有超過全班人數
            if (groupSize > seats.Length)
            {
                MessageBox.Show("每組人數不能超過全班人數！"); // 跳出提示
                return; // 結束執行
            }

            // 1. 洗牌：用 for 迴圈把每個位置都和一個隨機位置交換
            for (int i = 0; i < seats.Length; i++)
            {
                int r = rnd.Next(0, seats.Length); // 產生 0 到 陣列長度-1 的隨機索引
                int temp = seats[i];               // 把目前位置的座號先暫存
                seats[i] = seats[r];               // 把隨機位置的座號換到目前位置
                seats[r] = temp;                   // 把暫存的座號放回隨機位置
            }

            // 2. 分組並顯示
            lstResult.Items.Clear(); // 清空 lstResult，準備顯示分組結果

            int total = seats.Length;           // 取得全班總人數
            int fullGroups = total / groupSize; // 計算完整滿組的組數（商數）
            int remainder = total % groupSize;  // 計算除不盡剩下幾個人（餘數）

            // 用 for 迴圈印出所有完整滿組
            for (int g = 0; g < fullGroups; g++)
            {
                string line = "第 " + (g + 1) + " 組："; // 組別標題

                // 內層迴圈把這一組的座號接起來
                for (int j = 0; j < groupSize; j++)
                {
                    int index = g * groupSize + j; // 計算座號在 seats 陣列中的索引
                    line = line + seats[index];    // 把座號接到字串後面

                    // 如果不是這組的最後一個人，就在後面加頓號「、」
                    if (j < groupSize - 1)
                    {
                        line = line + "、";
                    }
                }
                lstResult.Items.Add(line); // 把這一組的完整文字加到 lstResult
            }

            // 如果除不盡（有剩餘人數），放在最後一組並標註「（剩餘）」
            if (remainder > 0)
            {
                string remLine = "第 " + (fullGroups + 1) + " 組（剩餘）："; // 剩餘組別標題
                int startIndex = fullGroups * groupSize; // 算出剩餘人員開始的陣列索引

                // 把剩下的座號接起來
                for (int j = 0; j < remainder; j++)
                {
                    remLine = remLine + seats[startIndex + j]; // 加上剩餘人員座號

                    // 如果不是最後一個人，就加頓號「、」
                    if (j < remainder - 1)
                    {
                        remLine = remLine + "、";
                    }
                }
                lstResult.Items.Add(remLine); // 把剩餘組別加到 lstResult
            }
            // 把計算好的滿組組數與剩餘人數顯示在 lblSummary 上
            lblSummary.Text = "共 " + fullGroups + " 組、剩餘 " + remainder + " 人";
        }
    }
}
