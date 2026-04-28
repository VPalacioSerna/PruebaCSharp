namespace PruebaCSharp.Response;

public class ServiceResponse<T>
{
    public T? Data { get; set; }
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
  
    //respuestas rapidas
    public static ServiceResponse<T> Ok(T data, string message = "Ok") =>
        new()
        {
            Data = data,
            Success = true,
            Message = message
        };

    public static ServiceResponse<T> Error(T data, string message) =>
        new()
        {
            Data = data,
            Success = false,
            Message =  message
        };
}