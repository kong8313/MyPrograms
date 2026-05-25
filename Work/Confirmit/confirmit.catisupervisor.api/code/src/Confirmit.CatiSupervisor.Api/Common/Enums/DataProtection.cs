namespace Confirmit.CatiSupervisor.Api.Common.Enums
{
    /// <summary>
    /// Defines available encryption methods. 
    /// Note that this class uses reflection to call internal framework functions. After each upgrade of the .Net framework make sure all the unit tests for this class is passed.
    /// </summary>
    public enum DataProtection
    {
        /// <summary>
        /// No encryption or validation
        /// </summary>
        None,

        /// <summary>
        /// Adds a hash code to validate that the data has not been tampered with
        /// </summary>
        Validation,

        /// <summary>
        /// Encrypt data without validation
        /// </summary>
        Encryption,

        /// <summary>
        /// Validate and encrypt data
        /// </summary>
        All
    }
}