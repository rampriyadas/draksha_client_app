namespace Test
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private static readonly HttpClient client = new HttpClient();
        private async void button1_Click(object sender, EventArgs e)
        {

            String org = RetValidLen(orgCode.Text, 100);
            String userName = RetValidLen(username.Text,100);
            String passWord = RetValidLen(password.Text, 100);
            if (userName == null || passWord == null) {message.Text = "Plese enter valid username and password";}
            else
            {

                message.Text = $"Details : {org}, {userName}, {passWord}";

                /*client.DefaultRequestHeaders.Clear();

                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue(
                        "token",
                        "b87442e0a1965029bc6b894bd72af10b8b3ee388c4e8ee"
                    );
                var values = new Dictionary<string, string>
                              {
                                  { "username", userName },
                                  { "password", passWord }
                              };

                var content = new FormUrlEncodedContent(values);

                var response = await client.PostAsync("http://www.example.com/recepticle.aspx", content);

                var responseString = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    message.Text = "Login successful!\n";

                }
                else
                {
                    message.Text = $"Error: {response.StatusCode}";
                }*/
            }



        }

        private void username_TextChanged(object sender, EventArgs e)
        {

        }

        private void password_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        public String RetValidLen(string str, int maxLength)

        {


            if (string.IsNullOrWhiteSpace(str))

            {

                return null;

            }

            string sanitizedStr = str.Trim().Replace("'", "");


            if (sanitizedStr.Length > maxLength)

            {

                return sanitizedStr.Substring(0, maxLength);

            }

            return sanitizedStr;

        }
    }
}




