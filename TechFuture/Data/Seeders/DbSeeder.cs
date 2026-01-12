using Microsoft.AspNetCore.Identity;
using TechFuture.Data.DTO;
using TechFuture.Models;

namespace TechFuture.Data
{
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext context, UserManager<User> userManager)
        {
            // Ако вече има категории, значи сийдът вече е изпълнен
            if (context.Categories.Any()) return;

            var random = new Random();

            // -------------------------
            // 1. Categories
            // -------------------------
            var categories = new List<Category>
            {
                new Category { Name = "Изкуствен Интелект" },
                new Category { Name = "Хардуер" },
                new Category { Name = "Софтуер" },
                new Category { Name = "Мобилни технологии" },
                new Category { Name = "Гейминг" },
                new Category { Name = "Киберсигурност" },
                new Category { Name = "Облачни технологии" },
                new Category { Name = "Наука и изследвания" },
                new Category { Name = "Роботика" },
                new Category { Name = "Виртуална реалност" }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();

            // -------------------------
            // 2. Tags
            // -------------------------
            var tags = new List<Tag>
            {
                new Tag { Name = "AI" },
                new Tag { Name = "ML" },
                new Tag { Name = "GPU" },
                new Tag { Name = "Cloud" },
                new Tag { Name = "Security" },
                new Tag { Name = "Gaming" },
                new Tag { Name = "Research" },
                new Tag { Name = "Mobile" },
                new Tag { Name = "VR" },
                new Tag { Name = "AR" },
                new Tag { Name = "Robotics" },
                new Tag { Name = "Hardware" },
                new Tag { Name = "Software" },
                new Tag { Name = "IoT" },
                new Tag { Name = "DevOps" }
            };
            context.Tags.AddRange(tags);
            context.SaveChanges();

            // -------------------------
            // 3. Identity Users & Authors
            // -------------------------
            var userInfos = new List<(string username, string email, string firstName, string lastName)>
            {
                ("ivanpetrov", "ivan@techfuture.com", "Иван", "Петров"),
                ("mariageorgieva", "maria@techfuture.com", "Мария", "Георгиева"),
                ("petardimitrov", "petar@techfuture.com", "Петър", "Димитров"),
                ("elenastoyanova", "elena@techfuture.com", "Елена", "Стоянова"),
                ("stanimir", "stanimir@techfuture.com", "Станимир", "Василев"),
                ("kristina", "kristina@techfuture.com", "Кристина", "Николова")
            };

            var authors = new List<AuthorDetails>();

            foreach (var info in userInfos)
            {
                // Създаване на User, ако не съществува
                var user = userManager.FindByNameAsync(info.username).Result;
                if (user == null)
                {
                    user = new User
                    {
                        UserName = info.username,
                        Email = info.email,
                        EmailConfirmed = true,
                        FirstName = info.firstName,
                        LastName = info.lastName,
                    };
                    userManager.CreateAsync(user, "Password123!").Wait();
                }

                // Създаване на AuthorDetails, свързан с User
                authors.Add(new AuthorDetails
                {
                    Nickname = info.username,
                    Biography = $"Биография на {info.firstName} {info.lastName}",
                    UserId = user.Id,
                    User = user
                });
            }
            context.AuthorDetails.AddRange(authors);
            context.SaveChanges();

            // -------------------------
            // 4. Articles
            // -------------------------
            if (!context.Articles.Any())
            {
                var articles = new List<Article>();
                var cachedCategories = context.Categories.ToList();
                var cachedAuthors = context.AuthorDetails.ToList();

                for (int i = 1; i <= 30; i++)
                {
                    var category = cachedCategories[random.Next(cachedCategories.Count)];
                    var author = cachedAuthors[random.Next(cachedAuthors.Count)];

                    var generated = GenerateArticle(category);

                    articles.Add(new Article
                    {
                        Title = generated.title,
                        Content = generated.content,
                        CategoryId = category.Id,
                        Category = category,
                        AuthorId = author.Id,
                        Author = author,
                        CreatedOn = DateTime.Now.AddDays(-random.Next(1, 90))
                    });
                }

                context.Articles.AddRange(articles);
                context.SaveChanges();

                // -------------------------
                // 5. ArticleTags (many-to-many)
                // -------------------------
                var articleTags = new List<ArticleTag>();
                foreach (var article in articles)
                {
                    var tagCount = random.Next(2, 5);
                    var usedTagIds = new HashSet<int>();
                    for (int t = 0; t < tagCount; t++)
                    {
                        var tag = tags[random.Next(tags.Count)];
                        if (!usedTagIds.Contains(tag.Id))
                        {
                            articleTags.Add(new ArticleTag
                            {
                                ArticleId = article.Id,
                                Article = article,
                                TagId = tag.Id,
                                Tag = tag
                            });
                            usedTagIds.Add(tag.Id);
                        }
                    }
                }
                context.ArticleTags.AddRange(articleTags);
                context.SaveChanges();

                // -------------------------
                // 6. Comments
                // -------------------------
                var commenterNames = new[] { "Георги", "Анна", "Мария", "Иван", "Петър", "Елена", "Кристина", "Станимир" };
                var comments = new List<Comment>();

                foreach (var article in articles)
                {
                    var commentCount = random.Next(1, 4);
                    for (int c = 0; c < commentCount; c++)
                    {
                        var commenter = commenterNames[random.Next(commenterNames.Length)];
                        comments.Add(new Comment
                        {
                            ArticleId = article.Id,
                            Content = $"Коментар {c + 1} за {article.Title} от {commenter}.",
                            AuthorName = commenter
                        });
                    }
                }
                context.Comments.AddRange(comments);
                context.SaveChanges();
            }
        }

        private static (string title, string content, string image) GenerateArticle(Category category)
        {
            return category.Name switch
            {
                "Изкуствен Интелект" => (
                    "Как изкуственият интелект променя бизнеса в България",
                    "През последните години изкуственият интелект навлиза активно в българския бизнес. "
                    + "Компании от сферата на финтех, логистика и маркетинг използват AI за автоматизация, "
                    + "анализ на данни и подобряване на обслужването на клиенти. "
                    + "Според експерти, внедряването на машинно обучение води до значително повишаване на ефективността.",
                    "/images/articles/ai-business-bg.jpg"
                ),

                "Киберсигурност" => (
                    "Нови киберзаплахи през 2025 г. и как да се защитим",
                    "Кибератаките стават все по-сложни, а фишинг кампаниите са насочени както към компании, така и към крайни потребители. "
                    + "Специалистите препоръчват използването на двуфакторна автентикация, редовни актуализации и обучение на персонала.",
                    "/images/articles/cybersecurity-2025.jpg"
                ),

                "Гейминг" => (
                    "Гейминг индустрията в България бележи сериозен ръст",
                    "Българските гейм студия се утвърждават на международната сцена. "
                    + "Разработката на инди игри и аутсорсинг услуги привлича инвестиции и млади специалисти.",
                    "/images/articles/gaming-bg.jpg"
                ),

                "Мобилни технологии" => (
                    "5G мрежите и бъдещето на мобилните технологии",
                    "С внедряването на 5G в България се отварят нови възможности за IoT, умни градове и автономни системи. "
                    + "Очаква се по-ниска латентност и по-високи скорости.",
                    "/images/articles/5g-bg.jpg"
                ),

                _ => (
                    $"Технологични тенденции в сферата на {category.Name}",
                    "Технологиите се развиват динамично и оказват влияние върху различни индустрии. "
                    + "Експертите прогнозират засилен интерес и инвестиции в близките години.",
                    "/images/articles/tech-default.jpg"
                )
            };
        }
    }
}
