# FileRepositories:
# Constructor
    1. we use (Path.Combine) to make filePath readable on any Operating system
# Delete Method
    * we choice RemoveAll because it remove everything that matches the condition
    * and doesn't care about the number of items in the list
    * and it doesn't need index 
# GetAll Method
    1. if file is empty or only white space
    2. ?? -> if file isn't empty and has JSON content, but the content doesn't match List<User> (null for example)
# ServiceFactory
    we make each service singleton -> one copy of service for app
    * Each call gives the same instance *
# OrderService
    * we do that because OrderItem is a struct and we can't edit the struct in the list directly
    * struct is a value type not a refrence
    * so when I get an element from the list, I get a copy not the refrence
    * therefore we copied the element to a new temporary variable, edit it, and returned it to its place into the List