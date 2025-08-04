using backend.Models;
using backend.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System.Security.Claims;
using MongoDB.Bson;

namespace backend.Services
{
    public class UserService
    {
        private readonly IMongoCollection<User> _users;

        public UserService(IOptions<MongoDBSettings> mongoDBSettings)
        {
            var mongoClient = new MongoClient(mongoDBSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDBSettings.Value.DatabaseName);
            _users = mongoDatabase.GetCollection<User>("Users");
        }

        public async Task<List<User>> GetAsync() =>
            await _users.Find(_ => true).ToListAsync();

        public async Task<User?> GetAsync(string id) =>
            await _users.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task<User?> GetByEmailAsync(string email) =>
            await _users.Find(x => x.Email == email).FirstOrDefaultAsync();

        public async Task CreateAsync(User newUser) =>
            await _users.InsertOneAsync(newUser);

        public async Task RemoveAsync(string id) =>
            await _users.DeleteOneAsync(x => x.Id == id);

        public async Task UpdateAsync(string id, User updatedUser)
        {
            Console.WriteLine($"[DEBUG] UserService.UpdateAsync - Début de la mise à jour pour l'ID: {id}");
            try
            {
                var existingUser = await _users.Find(x => x.Id == id).FirstOrDefaultAsync();
                if (existingUser == null)
                {
                    throw new Exception("User not found");
                }

                // Update modifiable fields
                Console.WriteLine("[DEBUG] Updating fields with new values:");
                
                // Detailed logging of incoming user object
                Console.WriteLine("[DEBUG] Incoming user object:");
                Console.WriteLine($"[DEBUG] FirstName: '{updatedUser.FirstName}'");
                Console.WriteLine($"[DEBUG] LastName: '{updatedUser.LastName}'");
                Console.WriteLine($"[DEBUG] Phone: '{updatedUser.Phone}'");
                Console.WriteLine($"[DEBUG] Email: '{updatedUser.Email}'");
                Console.WriteLine($"[DEBUG] Address: '{updatedUser.Address}'");
                Console.WriteLine($"[DEBUG] ProfilePhotoUrl: '{updatedUser.ProfilePhotoUrl}'");
                Console.WriteLine($"[DEBUG] ProfilePhotoData: '{(updatedUser.ProfilePhotoData != null ? "Present" : "null")}'");
                
                // Print incoming values for debugging
                Console.WriteLine($"[DEBUG] Incoming FirstName: '{updatedUser.FirstName}'");
                Console.WriteLine($"[DEBUG] Incoming LastName: '{updatedUser.LastName}'");
                Console.WriteLine($"[DEBUG] Existing FirstName: '{existingUser.FirstName}'");
                Console.WriteLine($"[DEBUG] Existing LastName: '{existingUser.LastName}'");

                // Helper function to handle partial updates
                string UpdateField(string? newValue, string? existingValue) =>
                    newValue ?? existingValue ?? string.Empty;

                var updatedFields = new User
                {
                    Id = existingUser.Id, // Preserve ID
                    FirstName = UpdateField(updatedUser.FirstName, existingUser.FirstName),
                    LastName = UpdateField(updatedUser.LastName, existingUser.LastName),
                    Email = UpdateField(updatedUser.Email, existingUser.Email),
                    Role = existingUser.Role, // Preserve role
                    Phone = UpdateField(updatedUser.Phone, existingUser.Phone),
                    Address = UpdateField(updatedUser.Address, existingUser.Address),
                    Education = UpdateField(updatedUser.Education, existingUser.Education),
                    Experience = UpdateField(updatedUser.Experience, existingUser.Experience),
                    Skills = UpdateField(updatedUser.Skills, existingUser.Skills),
                    Languages = UpdateField(updatedUser.Languages, existingUser.Languages),
                    LinkedIn = UpdateField(updatedUser.LinkedIn, existingUser.LinkedIn),
                    Portfolio = UpdateField(updatedUser.Portfolio, existingUser.Portfolio),
                    Bio = UpdateField(updatedUser.Bio, existingUser.Bio),
                        // Update photo fields only if new values are not null
                    ProfilePhotoUrl = updatedUser.ProfilePhotoUrl ?? existingUser.ProfilePhotoUrl,
                    ProfilePhotoData = updatedUser.ProfilePhotoData ?? existingUser.ProfilePhotoData,
                    CoverPhotoUrl = updatedUser.CoverPhotoUrl ?? existingUser.CoverPhotoUrl,
                    CoverPhotoData = updatedUser.CoverPhotoData ?? existingUser.CoverPhotoData,
                    
                    // Preserve sensitive and system fields
                    PasswordHash = existingUser.PasswordHash,
                    PasswordSalt = existingUser.PasswordSalt,
                    TwoFactorEnabled = existingUser.TwoFactorEnabled,
                    TwoFactorSecret = existingUser.TwoFactorSecret,
                    TwoFactorCode = existingUser.TwoFactorCode,
                    TwoFactorCodeExpiration = existingUser.TwoFactorCodeExpiration,
                    CreatedAt = existingUser.CreatedAt,
                    LastLogin = existingUser.LastLogin,
                    CV = existingUser.CV,
                    ProfilePicture = existingUser.ProfilePicture
                };

                // Create update definition with all fields
                // Replace the entire document except for the preserved fields
                // Log differences between existing and updated user
                Console.WriteLine("[DEBUG] Changes detected:");
                bool hasChanges = false;
                
                void LogChange<T>(string field, T oldValue, T newValue)
                {
                    // Special handling for photo fields to force update
                    if (field.Contains("Photo"))
                    {
                        Console.WriteLine($"[DEBUG] Force updating photo field {field}: '{oldValue?.ToString() ?? "null"}' -> '{newValue?.ToString() ?? "null"}'");
                        hasChanges = true;
                        return;
                    }
                    
                    if (!Equals(oldValue, newValue))
                    {
                        Console.WriteLine($"{field}: '{oldValue?.ToString() ?? "null"}' -> '{newValue?.ToString() ?? "null"}'");
                        hasChanges = true;
                    }
                }

                // Compare string fields with empty string handling
                bool IsStringChanged(string oldValue, string newValue)
                {
                    // If new value is empty/null, no change
                    if (string.IsNullOrWhiteSpace(newValue))
                        return false;

                    // Normalize strings for comparison
                    oldValue = oldValue?.Trim() ?? "";
                    newValue = newValue.Trim();
                    
                    Console.WriteLine($"[DEBUG] Comparing: '{oldValue}' with '{newValue}'");
                    return oldValue != newValue;
                }

                // Méthode spécifique pour gérer les champs de photos
                string? UpdatePhotoField(string? newValue, string? existingValue) =>
                    newValue ?? existingValue;

                // Mettre à jour les champs de photos
                updatedFields.ProfilePhotoUrl = UpdatePhotoField(updatedUser.ProfilePhotoUrl, existingUser.ProfilePhotoUrl);
                updatedFields.ProfilePhotoData = UpdatePhotoField(updatedUser.ProfilePhotoData, existingUser.ProfilePhotoData);
                updatedFields.CoverPhotoUrl = UpdatePhotoField(updatedUser.CoverPhotoUrl, existingUser.CoverPhotoUrl);
                updatedFields.CoverPhotoData = UpdatePhotoField(updatedUser.CoverPhotoData, existingUser.CoverPhotoData);

                // Log all field changes
                if (IsStringChanged(existingUser.FirstName, updatedFields.FirstName)) 
                    LogChange("FirstName", existingUser.FirstName, updatedFields.FirstName);
                if (IsStringChanged(existingUser.LastName, updatedFields.LastName)) 
                    LogChange("LastName", existingUser.LastName, updatedFields.LastName);
                if (IsStringChanged(existingUser.Email, updatedFields.Email)) 
                    LogChange("Email", existingUser.Email, updatedFields.Email);
                // Detailed logging for phone field test
                Console.WriteLine($"[DEBUG] Phone comparison - Existing: '{existingUser.Phone}', Updated: '{updatedFields.Phone}'");
                if (IsStringChanged(existingUser.Phone, updatedFields.Phone)) 
                {
                    LogChange("Phone", existingUser.Phone, updatedFields.Phone);
                    Console.WriteLine("[DEBUG] Phone number change detected!");
                }
                if (IsStringChanged(existingUser.Address, updatedFields.Address)) 
                    LogChange("Address", existingUser.Address, updatedFields.Address);
                if (IsStringChanged(existingUser.Education, updatedFields.Education)) 
                    LogChange("Education", existingUser.Education, updatedFields.Education);
                if (IsStringChanged(existingUser.Experience, updatedFields.Experience)) 
                    LogChange("Experience", existingUser.Experience, updatedFields.Experience);
                if (IsStringChanged(existingUser.Skills, updatedFields.Skills)) 
                    LogChange("Skills", existingUser.Skills, updatedFields.Skills);
                if (IsStringChanged(existingUser.Languages, updatedFields.Languages)) 
                    LogChange("Languages", existingUser.Languages, updatedFields.Languages);
                if (IsStringChanged(existingUser.LinkedIn, updatedFields.LinkedIn)) 
                    LogChange("LinkedIn", existingUser.LinkedIn, updatedFields.LinkedIn);
                if (IsStringChanged(existingUser.Portfolio, updatedFields.Portfolio)) 
                    LogChange("Portfolio", existingUser.Portfolio, updatedFields.Portfolio);
                if (IsStringChanged(existingUser.Bio, updatedFields.Bio)) 
                    LogChange("Bio", existingUser.Bio, updatedFields.Bio);

                // Handle photo fields with special null/empty handling
                void LogPhotoChange<T>(string field, T oldValue, T newValue)
                {
                    Console.WriteLine($"[DEBUG] Checking {field} - Old: '{oldValue}', New: '{newValue}'");
                    
                    // Always treat as a change and force an update
                    Console.WriteLine($"[DEBUG] {field} change detected - Old: '{oldValue}', New: '{newValue}'");
                    LogChange(field, oldValue, newValue);
                    hasChanges = true;
                }

                LogPhotoChange("ProfilePhotoUrl", existingUser.ProfilePhotoUrl, updatedFields.ProfilePhotoUrl);
                LogPhotoChange("ProfilePhotoData", existingUser.ProfilePhotoData, updatedFields.ProfilePhotoData);
                LogPhotoChange("CoverPhotoUrl", existingUser.CoverPhotoUrl, updatedFields.CoverPhotoUrl);
                LogPhotoChange("CoverPhotoData", existingUser.CoverPhotoData, updatedFields.CoverPhotoData);

                if (!hasChanges)
                {
                    Console.WriteLine("[DEBUG] No changes detected in any fields");
                }
                
                // Créer l'update definition qui inclut tous les champs
                var bsonDoc = new BsonDocument();
                
                // Helper method to safely add fields
                void AddField(string name, string value, bool isPhotoField = false)
                {
                    if (isPhotoField)
                    {
                        // Pour les champs photo, on préserve la valeur existante si la nouvelle est une chaîne vide
                        if (string.IsNullOrEmpty(value))
                        {
                            var existingValue = existingUser.GetType().GetProperty(name)?.GetValue(existingUser) as string;
                            bsonDoc.Add(name, existingValue != null ? new BsonString(existingValue) : BsonNull.Value);
                        }
                        else
                        {
                            bsonDoc.Add(name, new BsonString(value));
                        }
                    }
                    else
                    {
                        // Pour les autres champs, comportement normal
                        if (value != null)
                        {
                            bsonDoc.Add(name, new BsonString(value));
                        }
                        else
                        {
                            bsonDoc.Add(name, BsonNull.Value);
                        }
                    }
                }

                // Add all fields
                AddField("FirstName", updatedFields.FirstName);
                AddField("LastName", updatedFields.LastName);
                AddField("Email", updatedFields.Email);
                AddField("Phone", updatedFields.Phone);
                AddField("Address", updatedFields.Address);
                AddField("Education", updatedFields.Education);
                AddField("Experience", updatedFields.Experience);
                AddField("Skills", updatedFields.Skills);
                AddField("Languages", updatedFields.Languages);
                AddField("LinkedIn", updatedFields.LinkedIn);
                AddField("Portfolio", updatedFields.Portfolio);
                AddField("Bio", updatedFields.Bio);
                AddField("ProfilePhotoUrl", updatedUser.ProfilePhotoUrl, true);
                AddField("ProfilePhotoData", updatedUser.ProfilePhotoData, true);
                AddField("CoverPhotoUrl", updatedUser.CoverPhotoUrl, true);
                AddField("CoverPhotoData", updatedUser.CoverPhotoData, true);

                var updateDoc = new BsonDocument("$set", bsonDoc);

                var result = await _users.UpdateOneAsync(
                    x => x.Id == id,
                    updateDoc,
                    new UpdateOptions { IsUpsert = false }
                );

                Console.WriteLine($"[DEBUG] Update result - ModifiedCount: {result.ModifiedCount}, MatchedCount: {result.MatchedCount}");
                
                // Vérifier que les champs ont été correctement mis à jour
                var updatedDoc = await _users.Find(x => x.Id == id).FirstAsync();
                Console.WriteLine("[DEBUG] Valeurs finales des champs photo:");
                Console.WriteLine($"ProfilePhotoUrl: {(updatedDoc.ProfilePhotoUrl == null ? "null" : $"'{updatedDoc.ProfilePhotoUrl}'")}");
                Console.WriteLine($"ProfilePhotoData: {(updatedDoc.ProfilePhotoData == null ? "null" : "Present")}");
                Console.WriteLine($"CoverPhotoUrl: {(updatedDoc.CoverPhotoUrl == null ? "null" : $"'{updatedDoc.CoverPhotoUrl}'")}");
                Console.WriteLine($"CoverPhotoData: {(updatedDoc.CoverPhotoData == null ? "null" : "Present")}");
                
                Console.WriteLine("[DEBUG] Document mis à jour avec succès");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] UserService.UpdateAsync - Erreur: {ex.Message}");
                Console.WriteLine($"[ERROR] UserService.UpdateAsync - StackTrace: {ex.StackTrace}");
                throw;
            }
        }

        public async Task<User?> GetProfileAsync(ClaimsPrincipal userPrincipal)
        {
            var email = userPrincipal.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(email)) return null;
            return await GetByEmailAsync(email);
        }

        public async Task<bool> UpdateProfilePhotoAsync(string userId, string photoUrl, string base64Data)
        {
            var update = Builders<User>.Update
                .Set(u => u.ProfilePhotoUrl, photoUrl)
                .Set(u => u.ProfilePhotoData, base64Data);
            var result = await _users.UpdateOneAsync(u => u.Id == userId, update);
            return result.ModifiedCount > 0;
        }

        public async Task<bool> UpdateCoverPhotoAsync(string userId, string coverUrl, string base64Data)
        {
            var update = Builders<User>.Update
                .Set(u => u.CoverPhotoUrl, coverUrl)
                .Set(u => u.CoverPhotoData, base64Data);
            var result = await _users.UpdateOneAsync(u => u.Id == userId, update);
            return result.ModifiedCount > 0;
        }
    }
}
