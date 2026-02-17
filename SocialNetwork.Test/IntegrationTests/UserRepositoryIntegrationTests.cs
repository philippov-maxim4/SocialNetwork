using System;
using NUnit.Framework;
using SocialNetwork.DAL.Repositories;

namespace SocialNetwork.Test;

/// <summary>
/// Интеграционные тесты для репозитория пользователей.
/// Тесты ходят в реальную SQLite БД,
/// используют настоящий Dapper и SQL.
/// </summary>
public class UserRepositoryIntegrationTests
{
    private UserRepository _userRepository = null!;

    [SetUp]
    public void SetUp()
    {
        _userRepository = new UserRepository();
    }

    [Test]
    public void CreateAndFindByEmail_WritesAndReadsUser_FromDatabase()
    {
        var email = $"test_{Guid.NewGuid():N}@example.com";

        var entity = new ConsoleSocialNetwork.DAL.Entities.UserEntity
        {
            firstname = "FirstName",
            lastname = "LastName",
            email = email,
            password = "password123"
        };

        var rows = _userRepository.Create(entity);
        Assert.That(rows, Is.EqualTo(1), "Ожидали, что Create вернёт 1 изменённую строку.");

        var found = _userRepository.FindByEmail(email);

        Assert.Multiple(() =>
        {
            Assert.That(found, Is.Not.Null);
            Assert.That(found.email, Is.EqualTo(email));
            Assert.That(found.firstname, Is.EqualTo("FirstName"));
            Assert.That(found.lastname, Is.EqualTo("LastName"));
        });
    }
}

