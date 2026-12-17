using DevCardResumeWithReact.Server.Models;

namespace DevCardResumeWithReact.Server.Data;

/// <summary>Seed content extracted from the original template. Used only by DbInitializer.</summary>
public static class SeedData
{
    private const string SkillDescription =
        "List skills/technologies here. You can change the icon above to any of the 2000+ FontAwesome 5 free icons available. Aenean commodo ligula eget dolor.";

    private const string ProjectIntro =
        "Lorem ipsum dolor sit amet, consectetuer adipiscing elit. Cum sociis natoque penatibus et magnis dis parturient montes, nascetur ridiculus mus.";

    private const string BlogExcerpt =
        "Lorem ipsum dolor sit amet, consectetuer adipiscing elit. Aenean commodo ligula eget dolor. Aenean massa. Cum sociis natoque penatibus et magnis dis parturient...";

    private const string TestimonialQuote =
        "Simon is a brilliant software engineer! Lorem ipsum dolor sit amet, consectetuer adipiscing elit. Aenean commodo ligula eget dolor. Aenean massa. Cum sociis natoque penatibus et magnis.";

    private const string BlogBodyOne =
        "Lorem ipsum dolor sit amet, consectetuer adipiscing elit. Aenean commodo ligula eget dolor. Aenean massa. Cum sociis natoque penatibus et magnis dis parturient montes, nascetur ridiculus mus. Donec quam felis, ultricies nec, pellentesque eu, pretium quis, sem. Nulla consequat massa quis enim. Donec pede justo, fringilla vel, aliquet nec, vulputate eget, arcu.";

    private const string BlogBodyTwo =
        "In enim justo, rhoncus ut, imperdiet a, venenatis vitae, justo. Nullam dictum felis eu pede mollis pretium. Integer tincidunt. Cras dapibus. Vivamus elementum semper nisi. Aenean vulputate eleifend tellus. Aenean leo ligula, porttitor eu, consequat vitae, eleifend ac, enim.";

    private const string BlogBodyThree =
        "Lorem ipsum dolor sit amet consectetuer. Aenean massa cum sociis natoque penatibus. Lorem ipsum dolor sit amet consectetuer. Aenean massa cum sociis natoque penatibus.";

    private static readonly string[] SharedBlogBody = { BlogBodyOne, BlogBodyTwo, BlogBodyThree };


    internal static IReadOnlyList<Testimonial> BuildTestimonials() => new List<Testimonial>
    {
        new(TestimonialQuote, "Brandon James", "Project Manager, Google", "/assets/images/clients/profile-1.png"),
        new(TestimonialQuote, "Kate Sanders", "Project Manager, Uber", "/assets/images/clients/profile-2.png"),
        new(TestimonialQuote, "James Lee", "Product Manager, Amazon", "/assets/images/clients/profile-3.png"),
        new(TestimonialQuote, "James Lee", "Product Manager, Amazon", "/assets/images/clients/profile-4.png"),
        new(TestimonialQuote, "Olivia White", "Product Manager, Dropbox", "/assets/images/clients/profile-5.png"),
        new(TestimonialQuote, "Samuel Reyes", "CTO, StartupHub", "/assets/images/clients/profile-6.png"),
    };

    internal static ProfileDto BuildProfile() => new(
        Name: "Simon Doe",
        Title: "Senior Software Engineer",
        Bio: "Hi, my name is Simon Doe and I'm a senior software engineer. Welcome to my personal website!",
        Photo: "/assets/images/profile.png",
        PhotoLarge: "/assets/images/profile-lg.jpg",
        ResumePhoto: "/assets/images/resume-profile.png",
        Email: "simon.doe@yourwebsite.com",
        Socials: new List<SocialLink>
        {
            new("X (Twitter)", "fa-brands fa-x-twitter", "#"),
            new("LinkedIn", "fa-brands fa-linkedin-in", "#"),
            new("GitHub", "fa-brands fa-github-alt", "#"),
            new("Stack Overflow", "fa-brands fa-stack-overflow", "#"),
            new("CodePen", "fa-brands fa-codepen", "#"),
        },
        Skills: new List<SkillItem>
        {
            new("Vanilla JavaScript", new[] { "fa-brands fa-js-square" }, SkillDescription),
            new("Angular, React & Vue", new[] { "fa-brands fa-angular", "fa-brands fa-react", "fa-brands fa-vuejs" }, SkillDescription),
            new("Node.js", new[] { "fa-brands fa-node-js" }, SkillDescription),
            new("Python & Django", new[] { "fa-brands fa-python" }, SkillDescription),
            new("PHP", new[] { "fa-brands fa-php" }, SkillDescription),
            new("npm, Gulp & Grunt", new[] { "fa-brands fa-npm", "fa-brands fa-gulp", "fa-brands fa-grunt" }, SkillDescription),
            new("HTML & CSS", new[] { "fa-brands fa-html5", "fa-brands fa-css3-alt" }, SkillDescription),
            new("Sass & LESS", new[] { "fa-brands fa-sass", "fa-brands fa-less" }, SkillDescription),
        }
    );

    internal static CaseStudy BuildCaseStudy() => new(
        Summary: "Project intro goes here. In the intro it is a good idea to answer a potential client's need or problem so it is more likely to land your next project or job.",
        ClientDescription: "Short description of the client and project requirements. Lorem ipsum dolor sit amet, consectetuer adipiscing elit. Aenean commodo ligula eget dolor.",
        Requirements: new[]
        {
            "Lorem ipsum dolor sit amet, consectetuer adipiscing elit.",
            "Donec pede justo, fringilla vel, aliquet nec.",
            "Phasellus ullamcorper ipsum rutrum nunc.",
        },
        Challenge: "Lorem ipsum dolor sit amet, consectetuer adipiscing elit. Aenean commodo ligula eget dolor. Aenean massa. Cum sociis natoque penatibus et magnis dis parturient montes, nascetur ridiculus mus. Donec quam felis, ultricies nec, pellentesque eu, pretium quis, sem. Nulla consequat massa quis enim.",
        Approach: "Lorem ipsum dolor sit amet, consectetuer adipiscing elit. Aenean commodo ligula eget dolor. Aenean massa. Cum sociis natoque penatibus et magnis dis parturient montes, nascetur ridiculus mus. Donec quam felis, ultricies nec, pellentesque eu, pretium quis, sem. Nulla consequat massa quis enim. Donec pede justo, fringilla vel, aliquet nec, vulputate eget, arcu.",
        Results: new[]
        {
            new Metric("Efficiency", "20%", "up", "Metric description lorem ipsum dolor sit amet."),
            new Metric("Customer Satisfaction", "14%", "up", "Metric description lorem ipsum dolor sit amet."),
            new Metric("Sales Generated", "$130K", "", "Metric description lorem ipsum dolor sit amet."),
            new Metric("Overall Cost", "20%", "down", "Metric description lorem ipsum dolor sit amet."),
        },
        Testimonial: new Testimonial(TestimonialQuote, "Samuel Reyes", "Product Manager, Amazon", "/assets/images/clients/profile-6.png")
    );

    internal static IReadOnlyList<ProjectDetail> BuildProjects(CaseStudy caseStudy)
    {
        // Each row: slug, client, image number, categories.
        var rows = new (string Client, string[] Categories)[]
        {
            ("Google",      new[] { "mobileapp", "frontend" }),
            ("Dropbox",     new[] { "webapp", "frontend" }),
            ("Google",      new[] { "mobileapp" }),
            ("Startup Hub", new[] { "webapp", "backend" }),
            ("SalesForce",  new[] { "mobileapp", "frontend" }),
            ("Uber",        new[] { "webapp", "backend" }),
            ("Lyft",        new[] { "webapp", "frontend", "backend" }),
            ("GitLab",      new[] { "webapp", "frontend" }),
        };

        var list = new List<ProjectDetail>();
        for (var i = 0; i < rows.Length; i++)
        {
            var n = i + 1;
            list.Add(new ProjectDetail(
                Slug: $"project-{n}",
                Title: "Project Heading",
                Intro: ProjectIntro,
                Client: rows[i].Client,
                Image: $"/assets/images/project/project-{n}.jpg",
                Categories: rows[i].Categories,
                Website: "clientsite.com",
                CaseStudy: caseStudy));
        }
        return list;
    }

    internal static IReadOnlyList<BlogPost> BuildBlogPosts() => new List<BlogPost>
    {
        new("top-3-javascript-frameworks", "Top 3 JavaScript Frameworks", BlogExcerpt,
            "/assets/images/blog/blog-post-thumb-card-1.jpg", "2 days ago", "5 min", 8, SharedBlogBody,
            new CodeSample("javascript",
                "const frameworks = ['React', 'Vue', 'Svelte'];\nframeworks.forEach((name) => console.log(`Learning ${name}`));")),
        new("about-remote-working", "About Remote Working", BlogExcerpt,
            "/assets/images/blog/blog-post-thumb-card-2.jpg", "3 months ago", "3 min", 26, SharedBlogBody, null),
        new("full-stack-developer-guide", "A Guide to Becoming a Full-Stack Developer", BlogExcerpt,
            "/assets/images/blog/blog-post-thumb-card-3.jpg", "2 months ago", "15 min", 3, SharedBlogBody, null),
        new("high-performance-javascript", "High Performance JavaScript", BlogExcerpt,
            "/assets/images/blog/blog-post-thumb-card-4.jpg", "1 month ago", "8 min", 12, SharedBlogBody, null),
        new("learn-react-in-24-hours", "Learn React in 24 Hours", BlogExcerpt,
            "/assets/images/blog/blog-post-thumb-card-5.jpg", "2 months ago", "10 min", 23, SharedBlogBody, null),
        new("desktop-apps-with-html-css-js", "How to Build Desktop Apps with HTML, CSS and JavaScript", BlogExcerpt,
            "/assets/images/blog/blog-post-thumb-card-6.jpg", "3 months ago", "2 min", 1, SharedBlogBody, null),
    };

    internal static ServicesDto BuildServices()
    {
        const string packageDesc = "lorem ipsum dolor sit amet, consectetuer adipiscing elit. Aenean commodo ligula eget dolor.";
        const string featureDesc = "Optional feature description goes here. Lorem ipsum dolor sit amet, consectetuer adipiscing elit.";

        return new ServicesDto(
            Packages: new List<PricingPackage>
            {
                new("Basic", "$900", "A small app " + packageDesc),
                new("Standard", "$2500", "A medium app " + packageDesc),
                new("Premium", "$5000+", "A complex app " + packageDesc),
            },
            Features: new List<PricingFeature>
            {
                new("Feature Lorem", featureDesc, new[] { true, true, true }),
                new("Feature Ipsum", featureDesc, new[] { true, true, true }),
                new("Feature Commodo", "", new[] { true, true, true }),
                new("Feature Consectetuer", "", new[] { false, true, true }),
                new("Feature Aenean", "", new[] { false, false, true }),
            });
    }

    internal static ResumeDto BuildResume()
    {
        const string roleText = "Role description goes here. Lorem ipsum dolor sit amet, consectetuer adipiscing elit. Aenean commodo ligula eget dolor. Aenean massa.";

        return new ResumeDto(
            Summary: "Summarise your career here. Donec quam felis, ultricies nec, pellentesque eu. Lorem ipsum dolor sit amet, consectetuer adipiscing elit. Aenean commodo ligula eget dolor. Aenean massa. Cum sociis natoque penatibus et magnis dis parturient montes, nascetur ridiculus mus.",
            Contact: new ResumeContact("0123 4567 890", "simon@yourwebsite.com", "www.yourwebsite.com", "New York"),
            Experience: new List<ExperienceItem>
            {
                new("Senior Software Engineer", "Google", "2019 – Present", roleText,
                    new[] { "Lorem ipsum dolor sit amet, consectetuer.", "Aenean commodo ligula eget dolor.", "Etiam ultricies nisi vel augue." }),
                new("Lead Software Developer", "Apple", "2016 – 2019", roleText,
                    new[] { "Lorem ipsum dolor sit amet, consectetuer.", "Aenean commodo ligula eget dolor." }),
                new("Senior Software Developer", "Dropbox", "2014 – 2016", roleText, Array.Empty<string>()),
                new("Senior Developer", "Uber", "2013 – 2014", roleText, Array.Empty<string>()),
                new("Backend Developer", "Amazon", "2014 – 2016", roleText, Array.Empty<string>()),
                new("Frontend Developer", "Startup", "2013 – 2014", roleText, Array.Empty<string>()),
            },
            Projects: new List<ResumeProject>
            {
                new("Project Lorem Ipsum", "Open Source", "You can use this section for your side projects. You can provide a project link here as well. Lorem ipsum dolor sit amet, consectetuer adipiscing elit."),
                new("Project Sed Fringilla", "Open Source", "You can use this section for your side projects. Cras dapibus. Vivamus elementum semper nisi. Aenean vulputate eleifend tellus."),
                new("Project Praesent", "Open Source", "You can use this section for your side projects. Cras dapibus. Vivamus elementum semper nisi. Aenean vulputate eleifend tellus."),
            },
            Skills: new ResumeSkills(
                Technical: new[]
                {
                    "JavaScript / Angular / React / Vue", "Python / Ruby / PHP", "Node.js / ASP.NET",
                    "PostgreSQL / MySQL", "Object-oriented design", "Design and implement database structures",
                    "Lead and deliver complex software systems",
                },
                Professional: new[] { "Effective communication", "Team player", "Strong problem solver", "Good time management" }),
            Education: new List<EducationItem>
            {
                new("MSc in Computer Science", "University College London", "2010 – 2011"),
                new("BSc Maths and Physics", "Imperial College London", "2007 – 2010"),
            },
            Awards: new List<AwardItem>
            {
                new("Award Lorem Ipsum", "Microsoft", "2019"),
                new("Award Donec Sodales", "Oracle", "2017"),
            },
            Languages: new List<LanguageItem>
            {
                new("English", "Native"),
                new("Spanish", "Professional"),
            },
            Interests: new[] { "Climbing", "Snowboarding", "Photography", "Travelling" });
    }
}
