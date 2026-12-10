using ecomm_app.dal_layer;
using ecomm_app.dal_layer.interfaces;
using ecomm_app.dal_layer.models;
using ecomm_app.dal_layer.repository;
using ecomm_app.dal_layer.models.enums;

//DBContext dBContext = new DBContext();

//IUserRepository userRepository = new UserRepository(dBContext);
//User user1 = new User
//{
//    Id = Guid.NewGuid(),
//    FirstName = "Ashutosh",
//    LastName = "Sawant",
//    Address = "123 Main St",
//    Email = "ashutoshsawant1502@gmail.com",
//    PasswordHash = "hashed_password",
//    PhoneNumber = "1234567890",
//    Role = UserRole.Admin,
//};

//User user2 = new User
//{
//    Id = Guid.NewGuid(),
//    FirstName = "User1",
//    LastName = "",
//    Address = "123 Main St",
//    Email = "user123@gmail.com",
//    PasswordHash = "hashed_password",
//    PhoneNumber = "9876543210",
//    Role = UserRole.Customer,
//};

//await userRepository.AddAsync(user1);
//await userRepository.AddAsync(user2);
//await userRepository.SaveChangesAsync();
//Console.WriteLine("User added successfully.");

//var fetchedUser1 = await userRepository.GetByEmailAsync("ashutoshsawant1502@gmail.com");
//var fetchedUser2 = await userRepository.GetByEmailAsync("user123@gmail.com");

//if (fetchedUser != null)
//{
//    Console.WriteLine($"User Fetched: {fetchedUser.FirstName} {fetchedUser.LastName} - {fetchedUser.Email}");
//}
//else
//{
//    Console.WriteLine("User not found.");
//}

//delete the current inserted user
//await userRepository.DeleteAsync(fetchedUser1.Id);
//await userRepository.DeleteAsync(fetchedUser2.Id);
//await userRepository.SaveChangesAsync();