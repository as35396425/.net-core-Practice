using System;
namespace WebApplication2._Middleware
{ 
/// <summary>
/// Summary description for Class1
/// </summary>
	public class TestMiddleware 
	{	
		private readonly RequestDelegate _next;
        public TestMiddleware(RequestDelegate next )
		{
			_next = next;
        }

		public async Task Invoke(HttpContext context)
		{

			context.Response.WriteAsync("TestMiddleware request.\n");
            await _next(context);
        }
	}
}