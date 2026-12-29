using System.Collections.Generic;

namespace CrystalFrost.Client.Credentials
{
    /// <summary>
    /// Defines the interface for a credentials store.
    /// Defines a store for managing login credentials, with methods for loading and saving.
    /// </summary>
    public interface ICredentialsStore : IList<LoginCredential>
    {
        /// <summary>
        /// Loads the credentials from the store.
        /// </summary>
        void Load();
        /// <summary>
        /// Saves the credentials to the store.
        /// Loads credentials from a persistent source.

        /// Saves credentials to a persistent source.
        /// </summary>
        void Save();
    }
}
