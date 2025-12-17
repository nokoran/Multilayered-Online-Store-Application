namespace Application
{
    /// <summary>
    /// 
    /// </summary>
    public interface IConsole
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        void Write(string message);
        /// <summary>
        /// Writes line into console.
        /// </summary>
        /// <param name="message"></param>
        void WriteLine(string message);
        /// <summary>
        /// Reads input from console.
        /// </summary>
        /// <returns></returns>
        string ReadLine();
    }
}