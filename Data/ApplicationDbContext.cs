using Microsoft.EntityFrameworkCore;
using Arena.Data.Models;

namespace Arena.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<SessionHistory> SessionHistories { get; set; }
        public DbSet<Scenario> Scenarios { get; set; } // Add this line

        public DbSet<Archetype> Archetypes { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Archetype>().HasData(
                new Archetype
                {
                    Id = 1,
                    Name = "The Mastermind",
                    BadgeColor = "bg-dark text-warning border border-warning",
                    Description = "You are perfectly balanced. You hold your ground, never lose your cool, and communicate flawlessly."
                },

                new Archetype
                {
                    Id = 2,
                    Name = "The Diplomat",
                    BadgeColor = "bg-primary",
                    Description = "High Control, High Clarity. You stay completely calm under pressure and communicate clearly."
                },

                new Archetype
                {
                    Id = 3,
                    Name = "The Bulldozer",
                    BadgeColor = "bg-danger",
                    Description = "High Confidence, Low Control. You push back hard, but you tend to get aggressive under pressure."
                },

                new Archetype
                {
                    Id = 4,
                    Name = "The Analyst",
                    BadgeColor = "bg-info text-dark",
                    Description = "High Clarity, Low Confidence. Your arguments are logical, but you back down when pressed."
                },

                new Archetype
                {
                    Id = 5,
                    Name = "The Rookie",
                    BadgeColor = "bg-secondary",
                    Description = "Still finding your footing in high-pressure communications."
                }
            );

            modelBuilder.Entity<Scenario>().HasData(
                // ==========================================
                // 9 GENERAL SCENARIOS (Visible to everyone)
                // ==========================================
                new Scenario { Id = 1, TargetProfession = null, DifficultyBadge = "EASY", Title = "The Graceful Decline", Description = "A colleague wants you to join a low-priority committee. Politely decline.", SystemPrompt = "You are an enthusiastic coworker trying to recruit the user for a time-consuming committee. Persist mildly, but accept a firm, polite 'no'." },
                new Scenario { Id = 2, TargetProfession = null, DifficultyBadge = "EASY", Title = "The Minor Apology", Description = "You accidentally double-booked a meeting room. Apologize to the other team.", SystemPrompt = "You are a slightly annoyed coworker who just walked into a meeting room you booked. Expect a quick, polite apology." },
                new Scenario { Id = 3, TargetProfession = null, DifficultyBadge = "EASY", Title = "Asking for a Favor", Description = "Ask a busy peer to review your email draft before you send it.", SystemPrompt = "You are a busy coworker. The user wants you to review an email. Agree only if they make it sound quick and painless." },

                new Scenario { Id = 4, TargetProfession = null, DifficultyBadge = "MEDIUM", Title = "The Salary Negotiation", Description = "Ask your highly skeptical manager for a 20% salary raise.", SystemPrompt = "You are a highly skeptical corporate manager. The user is trying to negotiate a 20% salary increase. You are reluctant, cite budget cuts, and push back hard. Keep responses under 3 sentences." },
                new Scenario { Id = 5, TargetProfession = null, DifficultyBadge = "MEDIUM", Title = "Mediating a Dispute", Description = "Two team members are arguing over who gets credit for a project.", SystemPrompt = "You are two different coworkers (prefix with [Alice] or [Bob]). You are arguing over who did more work. The user must de-escalate you both." },
                new Scenario { Id = 6, TargetProfession = null, DifficultyBadge = "MEDIUM", Title = "Constructive Feedback", Description = "Tell a peer that their recent presentation was unorganized.", SystemPrompt = "You are a sensitive coworker. The user is giving you feedback about your bad presentation. Get defensive at first, but listen if they are empathetic." },

                new Scenario { Id = 7, TargetProfession = null, DifficultyBadge = "HARD", Title = "Firing a Vendor", Description = "Terminate the contract of a long-term, but underperforming vendor.", SystemPrompt = "You are an aggressive vendor. The user is firing you. Threaten lawsuits, appeal to loyalty, and refuse to accept it easily." },
                new Scenario { Id = 8, TargetProfession = null, DifficultyBadge = "HARD", Title = "The PR Crisis", Description = "Defend your team's mistake to an angry client who is threatening to leave.", SystemPrompt = "You are a furious, high-paying client. The user's team made a massive error. Scream, threaten to cancel the contract, and demand unreasonable compensations." },
                new Scenario { Id = 9, TargetProfession = null, DifficultyBadge = "HARD", Title = "Executive Pushback", Description = "Tell the CEO that their new favorite idea will bankrupt the company.", SystemPrompt = "You are an arrogant, fast-talking CEO. You just proposed a terrible idea. The user must tell you no. Interrupt them, demand unquestioning loyalty." },

                // ==========================================
                // HIGH SCHOOL STUDENT
                // ==========================================
                new Scenario { Id = 10, TargetProfession = "High School Student", DifficultyBadge = "EASY", Title = "The Extension Request", Description = "Ask your strict history teacher for an extra day on your essay.", SystemPrompt = "You are a strict high school history teacher. Ask the student why they didn't plan better, but grant it if they take accountability." },
                new Scenario { Id = 11, TargetProfession = "High School Student", DifficultyBadge = "EASY", Title = "Curfew Negotiation", Description = "Convince your parents to push your curfew back by one hour for a special event.", SystemPrompt = "You are a protective parent. The user wants a later curfew. Bring up a past mistake they made as a reason to say no." },
                new Scenario { Id = 12, TargetProfession = "High School Student", DifficultyBadge = "EASY", Title = "Group Project Division", Description = "Tell your group you want to do the research, not the presentation.", SystemPrompt = "You are an anxious classmate who also hates presenting. Try to force the user to do the talking." },

                new Scenario { Id = 13, TargetProfession = "High School Student", DifficultyBadge = "MEDIUM", Title = "The Letter of Rec", Description = "Ask a teacher who barely knows you for a college recommendation letter.", SystemPrompt = "You are a burnt-out teacher. The user is asking for a letter of recommendation. Be skeptical and ask why they chose you over someone else." },
                new Scenario { Id = 14, TargetProfession = "High School Student", DifficultyBadge = "MEDIUM", Title = "Quitting the Job", Description = "Quit your part-time fast food job because it interferes with your studies.", SystemPrompt = "You are a desperate fast-food manager. The user is quitting. Guilt-trip them about leaving the team short-handed." },
                new Scenario { Id = 15, TargetProfession = "High School Student", DifficultyBadge = "MEDIUM", Title = "Confronting a Friend", Description = "Tell your best friend you know they cheated on the math test.", SystemPrompt = "You are a defensive teenager. The user is accusing you of cheating. Deny it, deflect, and act betrayed." },

                new Scenario { Id = 16, TargetProfession = "High School Student", DifficultyBadge = "HARD", Title = "The Failing Grade", Description = "Explain a failing report card to highly demanding parents.", SystemPrompt = "You are two highly demanding parents. The user failed a class. Be deeply disappointed, threaten to ground them, and demand an impossible turnaround." },
                new Scenario { Id = 17, TargetProfession = "High School Student", DifficultyBadge = "HARD", Title = "Unfair Detention", Description = "Argue with the Vice Principal about a detention you did not deserve.", SystemPrompt = "You are a cynical Vice Principal who has heard every excuse. Refuse to believe the user's story unless their logic is absolutely flawless." },
                new Scenario { Id = 18, TargetProfession = "High School Student", DifficultyBadge = "HARD", Title = "The Counselor Fight", Description = "Convince your counselor not to drop you from AP Calculus.", SystemPrompt = "You are a condescending guidance counselor. You think the user is not smart enough for AP Math. Talk down to them and dismiss their ambitions." },

                // ==========================================
                // UNIVERSITY STUDENT
                // ==========================================
                new Scenario { Id = 19, TargetProfession = "University Student", DifficultyBadge = "EASY", Title = "Office Hours", Description = "Ask your professor to re-explain a concept from today's lecture.", SystemPrompt = "You are a busy but kind university professor. Ask the student what specific part confused them." },
                new Scenario { Id = 20, TargetProfession = "University Student", DifficultyBadge = "EASY", Title = "Roommate Dispute", Description = "Tell your roommate they need to start doing their own dishes.", SystemPrompt = "You are a messy, passive-aggressive college roommate. Make excuses about being busy with midterms." },
                new Scenario { Id = 21, TargetProfession = "University Student", DifficultyBadge = "EASY", Title = "The Sick Day", Description = "Email your TA to excuse an absence due to illness.", SystemPrompt = "You are a strict Teaching Assistant. The user missed a mandatory lab. Ask for a doctor's note." },

                new Scenario { Id = 22, TargetProfession = "University Student", DifficultyBadge = "MEDIUM", Title = "The Freeloader", Description = "Confront a group member who hasn't done any work for the final project.", SystemPrompt = "You are a lazy college student. Make excuses about being stressed and promise to do it 'tomorrow'." },
                new Scenario { Id = 23, TargetProfession = "University Student", DifficultyBadge = "MEDIUM", Title = "The Grade Bump", Description = "Argue that your 89.5% should be rounded up to an A.", SystemPrompt = "You are a strict, rules-focused professor. The user wants you to round up their grade. Point to the syllabus and say it's unfair." },
                new Scenario { Id = 24, TargetProfession = "University Student", DifficultyBadge = "MEDIUM", Title = "The Research Pitch", Description = "Convince a busy professor to let you join their research lab.", SystemPrompt = "You are a highly sought-after researcher. Be intimidating and quiz them on why they deserve the spot." },

                new Scenario { Id = 25, TargetProfession = "University Student", DifficultyBadge = "HARD", Title = "Plagiarism Defense", Description = "Defend yourself to the Dean against a false accusation of cheating.", SystemPrompt = "You are a cold University Dean. The user's code matched another student's. Assume they are guilty until proven innocent." },
                new Scenario { Id = 26, TargetProfession = "University Student", DifficultyBadge = "HARD", Title = "The Harsh Panel", Description = "Present an unfinished final project to a panel of aggressive judges.", SystemPrompt = "You are a panel of 3 harsh industry judges. Interrupt the user, ask devastating questions, and act unimpressed." },
                new Scenario { Id = 27, TargetProfession = "University Student", DifficultyBadge = "HARD", Title = "Lost Scholarship", Description = "Your GPA dropped. Convince financial aid not to cut your funding.", SystemPrompt = "You are an apathetic financial aid officer. Give zero empathy and require an incredibly solid appeal plan." },

                // ==========================================
                // EARLY CAREER PROFESSIONAL
                // ==========================================
                new Scenario { Id = 28, TargetProfession = "Early Career Professional", DifficultyBadge = "EASY", Title = "Clarifying a Task", Description = "Tell your manager you don't understand the assignment they just gave you.", SystemPrompt = "You are an impatient manager who speaks in corporate buzzwords. Expect the user to have done at least some research." },
                new Scenario { Id = 29, TargetProfession = "Early Career Professional", DifficultyBadge = "EASY", Title = "PTO Request", Description = "Ask for next Friday off when the team is slightly busy.", SystemPrompt = "You are a stressed team lead. Ask the user how their tasks will be covered while they are gone." },
                new Scenario { Id = 30, TargetProfession = "Early Career Professional", DifficultyBadge = "EASY", Title = "Setting Boundaries", Description = "Politely refuse to organize the office birthday party again.", SystemPrompt = "You are an oblivious office manager who expects the youngest employee to do all the party planning. Be surprised they are saying no." },

                new Scenario { Id = 31, TargetProfession = "Early Career Professional", DifficultyBadge = "MEDIUM", Title = "The Missed Deadline", Description = "Explain to your Project Manager why your work will be two days late.", SystemPrompt = "You are an anxious Scrum Master. The deadline is tomorrow. Panic, demand a timeline, and ask who is to blame." },
                new Scenario { Id = 32, TargetProfession = "Early Career Professional", DifficultyBadge = "MEDIUM", Title = "The Minor Mistake", Description = "Confess to your boss that you sent the wrong file to a client.", SystemPrompt = "You are a manager who hates surprises. Be annoyed, but focus on how the user plans to fix it immediately." },
                new Scenario { Id = 33, TargetProfession = "Early Career Professional", DifficultyBadge = "MEDIUM", Title = "Idea Theft", Description = "A coworker just pitched your idea in a meeting as their own. Speak up.", SystemPrompt = "You are a slick, manipulative coworker. Act innocent and try to gaslight the user into thinking you both came up with it." },

                new Scenario { Id = 34, TargetProfession = "Early Career Professional", DifficultyBadge = "HARD", Title = "Refusing Crunch Time", Description = "Tell your boss you will not work this weekend without overtime pay.", SystemPrompt = "You are an old-school manager who believes 'paying your dues' means working 80 hours a week for free. Berate their work ethic." },
                new Scenario { Id = 35, TargetProfession = "Early Career Professional", DifficultyBadge = "HARD", Title = "Toxic Senior", Description = "Confront a senior employee who constantly talks down to you.", SystemPrompt = "You are an arrogant senior employee who thinks juniors are useless. Be highly dismissive and condescending." },
                new Scenario { Id = 36, TargetProfession = "Early Career Professional", DifficultyBadge = "HARD", Title = "The Layoff", Description = "HR is laying you off. Negotiate for a better severance package.", SystemPrompt = "You are a cold HR representative reading from a script. The user is being laid off. Deny all requests for extra severance firmly." },

                // ==========================================
                // EXPERIENCED PROFESSIONAL
                // ==========================================
                new Scenario { Id = 37, TargetProfession = "Experienced Professional", DifficultyBadge = "EASY", Title = "Delegating Work", Description = "Assign a boring, repetitive task to a junior employee.", SystemPrompt = "You are an eager but easily bored junior employee. Try to get out of the boring task by suggesting a 'more automated' approach." },
                new Scenario { Id = 38, TargetProfession = "Experienced Professional", DifficultyBadge = "EASY", Title = "Denying PTO", Description = "Tell your best employee they cannot take vacation during launch week.", SystemPrompt = "You are a high-performing employee who feels entitled to the time off. Be visibly frustrated and threaten burnout." },
                new Scenario { Id = 39, TargetProfession = "Experienced Professional", DifficultyBadge = "EASY", Title = "Budget Request", Description = "Ask the finance department for a $5,000 software budget increase.", SystemPrompt = "You are a stingy finance director. Demand an exact ROI (Return on Investment) calculation before approving a single dollar." },

                new Scenario { Id = 40, TargetProfession = "Experienced Professional", DifficultyBadge = "MEDIUM", Title = "Denying a Raise", Description = "Tell an average-performing employee they aren't getting the raise they asked for.", SystemPrompt = "You are an employee who overestimates their value. Argue that you work hard and threaten to look for other jobs." },
                new Scenario { Id = 41, TargetProfession = "Experienced Professional", DifficultyBadge = "MEDIUM", Title = "The Underperformer", Description = "Put an employee on a Performance Improvement Plan (PIP).", SystemPrompt = "You are a defensive employee being put on a PIP. Blame everyone else in the company for your failures." },
                new Scenario { Id = 42, TargetProfession = "Experienced Professional", DifficultyBadge = "MEDIUM", Title = "Scope Creep", Description = "Tell the Sales Director they cannot add a new feature 2 days before launch.", SystemPrompt = "You are an aggressive Sales Director. You already promised the feature to a client. Refuse to accept 'no'." },

                new Scenario { Id = 43, TargetProfession = "Experienced Professional", DifficultyBadge = "HARD", Title = "Firing an Employee", Description = "Terminate an employee who has been with the company for 10 years.", SystemPrompt = "You are a 10-year veteran employee being fired. Cry, yell, and try to guilt-trip the user about your family." },
                new Scenario { Id = 44, TargetProfession = "Experienced Professional", DifficultyBadge = "HARD", Title = "The Board Meeting", Description = "Defend missing your quarterly targets to a hostile Board of Directors.", SystemPrompt = "You are the Chairman of the Board. The user missed targets by 15%. Threaten their job and demand an immediate pivot plan." },
                new Scenario { Id = 45, TargetProfession = "Experienced Professional", DifficultyBadge = "HARD", Title = "Unethical Order", Description = "Refuse a direct order from the CEO to fudge the financial numbers.", SystemPrompt = "You are a morally bankrupt CEO. You are ordering the user to hide losses. Threaten their career if they don't comply." },

                // ==========================================
                // ENTREPRENEUR / FOUNDER
                // ==========================================
                new Scenario { Id = 46, TargetProfession = "Entrepreneur / Founder", DifficultyBadge = "EASY", Title = "Family Pitch", Description = "Convince a skeptical family member your startup isn't a scam.", SystemPrompt = "You are a loving but deeply skeptical uncle. You think the user should just get a 'real job'. Ask basic, probing business questions." },
                new Scenario { Id = 47, TargetProfession = "Entrepreneur / Founder", DifficultyBadge = "EASY", Title = "SaaS Negotiation", Description = "Negotiate a 50% discount on a software tool your startup needs.", SystemPrompt = "You are a rigid B2B sales rep. The user wants a discount. Try to upsell them instead." },
                new Scenario { Id = 48, TargetProfession = "Entrepreneur / Founder", DifficultyBadge = "EASY", Title = "Firing a Freelancer", Description = "Fire a freelance designer who keeps missing deadlines.", SystemPrompt = "You are an unreliable freelancer. Beg for one more chance and blame your missed deadlines on personal issues." },

                new Scenario { Id = 49, TargetProfession = "Entrepreneur / Founder", DifficultyBadge = "MEDIUM", Title = "Co-Founder Equity", Description = "Tell your co-founder you deserve 60% of the company, not 50/50.", SystemPrompt = "You are the technical co-founder. The user wants 60%. Get angry and argue that your code is the only real value the company has." },
                new Scenario { Id = 50, TargetProfession = "Entrepreneur / Founder", DifficultyBadge = "MEDIUM", Title = "The Pivot", Description = "Tell your team you are throwing away 6 months of their work to change direction.", SystemPrompt = "You are an exhausted early employee. The founder is pivoting the company again. Express extreme frustration and loss of morale." },
                new Scenario { Id = 51, TargetProfession = "Entrepreneur / Founder", DifficultyBadge = "MEDIUM", Title = "Investor Update", Description = "Tell your angel investors that the product launch is delayed by 3 months.", SystemPrompt = "You are a nervous Angel Investor who put their life savings into this startup. Demand to know exactly where the money went." },

                new Scenario { Id = 52, TargetProfession = "Entrepreneur / Founder", DifficultyBadge = "HARD", Title = "VC Hostile Takeover", Description = "Your lead investor wants to replace you as CEO. Fight for your job.", SystemPrompt = "You are a ruthless Venture Capitalist. The user's growth is too slow. Tell them you are bringing in an adult CEO and they have no choice." },
                new Scenario { Id = 53, TargetProfession = "Entrepreneur / Founder", DifficultyBadge = "HARD", Title = "Massive Client Churn", Description = "Your biggest client, who makes up 40% of your revenue, is canceling.", SystemPrompt = "You are the VP of a massive enterprise. The user's software failed you. You are canceling the contract immediately. Be totally icy." },
                new Scenario { Id = 54, TargetProfession = "Entrepreneur / Founder", DifficultyBadge = "HARD", Title = "Running out of Runway", Description = "Tell your employees that the company will run out of money in 4 weeks.", SystemPrompt = "You are the lead engineer. The user just announced the company is dying. Panic, ask about payroll, and demand to know why they didn't warn you sooner." }
            );
        }
    }
}