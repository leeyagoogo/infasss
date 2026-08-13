using System.ComponentModel.DataAnnotations;
using System.Text;

namespace INFASS.Models
{
    public class User
    {
        public string sql(string[] values, string[] numbers)
        {
            string val = "";
            string num = "";
            string table = "Users";

            for (int i = 0; i < values.Length; i++)
            {
                val += values[i];
                if (i < values.Length - 1)
                {
                    val += ",";
                }
            }

            for (int i = 0; i < numbers.Length; i++)
            {
                if (int.TryParse(numbers[i], out _))
                {
                    num += numbers[i];
                }
                else
                {
                    num += "'" + numbers[i] + "'";
                }
                if (i < numbers.Length - 1)
                {
                    num += ",";
                }
            }

            return "INSERT INTO" + " " + table + "(" + val + ")" + "\n" +
                   "VALUES" + "(" + num + ")";
        }

        public string SelectAll(string tableName)
        {
            string sql = "SELECT * FROM" + " " + tableName;
            return sql;
        }

        public string Delete(string tableName, string condition)
        {
            string sql = "DELETE * FROM" + " " + tableName + "\n" +
                         "WHERE" + " " + condition;
            return sql;
        }

        public string Update(string tableName, string[] numbers, string[] values)
        {
            string setclause = "";

            for (int i = 0; i < numbers.Length; i++)
            {
                setclause += numbers[i] + " = ";
                if (int.TryParse(values[i], out _))
                {
                    setclause += values[i];
                }
                else
                {
                    setclause += "'" + values[i] + "'";
                }
                if (i < numbers.Length - 1)
                {
                    setclause += ",\n";
                }
            }

            string output = "UPDATE" + " " + tableName + "\n" +
                             "SET" + " " + setclause;
            return output;
        }
    }
}