using System;
using System.Collections.Generic;

namespace MediatorChatRoom
{
    public interface IMediator
    {
        void RegisterUser(User user);
        void UnregisterUser(User user);
        void BroadcastMessage(string message, User sender);
        void SendPrivateMessage(string message, User sender, string recipientName);
    }

    public class ChatRoom : IMediator
    {
        private readonly Dictionary<string, User> _users = new();

        public void RegisterUser(User user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));
            if (_users.ContainsKey(user.Name))
            {
                Console.WriteLine($"Пользователь с именем '{user.Name}' уже в чате.");
                return;
            }
            _users[user.Name] = user;
            user.SetMediator(this);
            BroadcastSystemMessage($"{user.Name} присоединился к чату.");
        }

        public void UnregisterUser(User user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));
            if (_users.Remove(user.Name))
            {
                BroadcastSystemMessage($"{user.Name} покинул чат.");
            }
            else
            {
                Console.WriteLine($"Пользователь '{user.Name}' не найден в чате.");
            }
        }

        public void BroadcastMessage(string message, User sender)
        {
            if (sender == null) throw new ArgumentNullException(nameof(sender));
            if (!_users.ContainsKey(sender.Name))
            {
                Console.WriteLine($"Ошибка: пользователь '{sender.Name}' не является участником чата.");
                return;
            }

            foreach (var pair in _users)
            {
                var user = pair.Value;
                if (user.Name != sender.Name)
                    user.ReceiveMessage($"{sender.Name}: {message}");
            }
        }

        public void SendPrivateMessage(string message, User sender, string recipientName)
        {
            if (sender == null) throw new ArgumentNullException(nameof(sender));
            if (!_users.ContainsKey(sender.Name))
            {
                Console.WriteLine($"Ошибка: пользователь '{sender.Name}' не является участником чата.");
                return;
            }
            if (!_users.TryGetValue(recipientName, out var recipient))
            {
                Console.WriteLine($"Ошибка: получатель '{recipientName}' не найден в чате.");
                return;
            }

            recipient.ReceivePrivateMessage($"[Лично от {sender.Name}]: {message}");
        }

        private void BroadcastSystemMessage(string message)
        {
            foreach (var pair in _users)
            {
                pair.Value.ReceiveSystemMessage($"[Система]: {message}");
            }
        }
    }

    public class User
    {
        public string Name { get; }
        private IMediator _mediator;

        public User(string name)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }

        internal void SetMediator(IMediator mediator)
        {
            _mediator = mediator;
        }

        public void JoinChat(IMediator mediator)
        {
            if (mediator == null) throw new ArgumentNullException(nameof(mediator));
            mediator.RegisterUser(this);
        }

        public void LeaveChat()
        {
            _mediator?.UnregisterUser(this);
            _mediator = null;
        }

        public void SendMessage(string message)
        {
            _mediator?.BroadcastMessage(message, this);
        }

        public void SendPrivate(string recipientName, string message)
        {
            _mediator?.SendPrivateMessage(message, this, recipientName);
        }

        public void ReceiveMessage(string message)
        {
            Console.WriteLine($"{Name} получает сообщение: {message}");
        }

        public void ReceivePrivateMessage(string message)
        {
            Console.WriteLine($"{Name} получает приватное сообщение: {message}");
        }

        public void ReceiveSystemMessage(string message)
        {
            Console.WriteLine($"{Name} уведомление: {message}");
        }
    }

    class Program
    {
        static void Main()
        {
            var chat = new ChatRoom();

            var alice = new User("Alice");
            var bob = new User("Bob");
            var charlie = new User("Charlie");

            alice.JoinChat(chat);
            bob.JoinChat(chat);

            alice.SendMessage("Всем привет!");
            bob.SendMessage("Привет, Alice!");

            charlie.SendMessage("Я ещё не в чате, пытаюсь отправить сообщение...");

            charlie.JoinChat(chat);
            charlie.SendMessage("Теперь я в чате!");

            alice.SendPrivate("Charlie", "Привет в личку!");

            bob.LeaveChat();

            alice.SendMessage("Кто ещё здесь?");

            bob.SendMessage("Я уже вышел, но пытаюсь отправить сообщение...");

            alice.LeaveChat();
            charlie.LeaveChat();
        }
    }
}