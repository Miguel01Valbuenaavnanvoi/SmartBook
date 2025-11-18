// BusinessException.cs
using System;


namespace SmartBook.Domain.Exceptions
{ 

public class BusinessException : Exception
{
    public BusinessException(string message) : base(message) { }
}

}
