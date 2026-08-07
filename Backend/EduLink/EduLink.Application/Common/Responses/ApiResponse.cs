using System;
using System.Collections.Generic;
using System.Text;

namespace EduLink.Application.Common.Responses
{
    public class ApiResponse<T> 
    {
        public T? Data { get; set; }
        public string? Message { get; set; }
        public bool Succeeded { get; set; }  

        public static ApiResponse<T> Success(T data, string message = "Operation successful")
        {
            return new ApiResponse<T>
            {
                Data = data,
                Message = message,
                Succeeded = true
            };
        }

        public static ApiResponse<T> Failure(string message, T? data = default) 
        {
            return new ApiResponse<T>
            {
                Data = data,
                Message = message,
                Succeeded = false
            };
        }
    }
}
