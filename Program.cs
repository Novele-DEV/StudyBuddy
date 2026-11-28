builder.Services.AddDbContext<StudyBuddyDbContext>(options =>
    options.UseSqlite("Data Source=studybuddy.db"));
