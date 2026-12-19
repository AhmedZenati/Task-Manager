using Microsoft.Data.SqlClient;

namespace TaskManager.DAL;

public class TaskDal : ITaskDal
{
    public List<TaskEntity> GetAll()
    {
        var list = new List<TaskEntity>();
        string sql = "SELECT Id, Title, Description, DueDate, IsDone FROM Tasks";

        using (var con = Database.Instance.GetConnection())
        using (var cmd = new SqlCommand(sql, con))
        {
            con.Open();
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    var t = new TaskEntity();
                    t.Id = r.GetInt32(0);
                    t.Title = r.GetString(1);
                    t.Description = r.IsDBNull(2) ? "" : r.GetString(2);
                    if (!r.IsDBNull(3)) t.DueDate = r.GetDateTime(3);
                    t.IsDone = r.GetBoolean(4);
                    list.Add(t);
                }
            }
        }
        return list;
    }

    public void Add(TaskEntity t)
    {
        string sql = "INSERT INTO Tasks (Title, Description, DueDate, IsDone) VALUES (@Title, @Desc, @Due, @Done)";
        Execute(sql, t);
    }

    public void Update(TaskEntity t)
    {
        string sql = "UPDATE Tasks SET Title=@Title, Description=@Desc, DueDate=@Due, IsDone=@Done WHERE Id=@Id";
        Execute(sql, t);
    }

    public void Delete(int id)
    {
        using (var con = Database.Instance.GetConnection())
        using (var cmd = new SqlCommand("DELETE FROM Tasks WHERE Id=@Id", con))
        {
            cmd.Parameters.AddWithValue("@Id", id);
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }

    private void Execute(string sql, TaskEntity t)
    {
        using (var con = Database.Instance.GetConnection())
        using (var cmd = new SqlCommand(sql, con))
        {
            if (sql.Contains("@Id"))
                cmd.Parameters.AddWithValue("@Id", t.Id);
            cmd.Parameters.AddWithValue("@Title", t.Title);
            cmd.Parameters.AddWithValue("@Desc", t.Description);
            cmd.Parameters.AddWithValue("@Due", (object?)t.DueDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Done", t.IsDone);
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
