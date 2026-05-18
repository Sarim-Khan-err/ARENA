using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Arena.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleSpecificScenarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "DifficultyBadge", "SystemPrompt", "Title" },
                values: new object[] { "A colleague wants you to join a low-priority committee. Politely decline.", "EASY", "You are an enthusiastic coworker trying to recruit the user for a time-consuming committee. Persist mildly, but accept a firm, polite 'no'.", "The Graceful Decline" });

            migrationBuilder.UpdateData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "DifficultyBadge", "SystemPrompt", "TargetProfession", "Title" },
                values: new object[] { "You accidentally double-booked a meeting room. Apologize to the other team.", "EASY", "You are a slightly annoyed coworker who just walked into a meeting room you booked. Expect a quick, polite apology.", null, "The Minor Apology" });

            migrationBuilder.InsertData(
                table: "Scenarios",
                columns: new[] { "Id", "CreatedByUserId", "Description", "DifficultyBadge", "IsCustom", "SystemPrompt", "TargetProfession", "Title" },
                values: new object[,]
                {
                    { 3, null, "Ask a busy peer to review your email draft before you send it.", "EASY", false, "You are a busy coworker. The user wants you to review an email. Agree only if they make it sound quick and painless.", null, "Asking for a Favor" },
                    { 4, null, "Ask your highly skeptical manager for a 20% salary raise.", "MEDIUM", false, "You are a highly skeptical corporate manager. The user is trying to negotiate a 20% salary increase. You are reluctant, cite budget cuts, and push back hard. Keep responses under 3 sentences.", null, "The Salary Negotiation" },
                    { 5, null, "Two team members are arguing over who gets credit for a project.", "MEDIUM", false, "You are two different coworkers (prefix with [Alice] or [Bob]). You are arguing over who did more work. The user must de-escalate you both.", null, "Mediating a Dispute" },
                    { 6, null, "Tell a peer that their recent presentation was unorganized.", "MEDIUM", false, "You are a sensitive coworker. The user is giving you feedback about your bad presentation. Get defensive at first, but listen if they are empathetic.", null, "Constructive Feedback" },
                    { 7, null, "Terminate the contract of a long-term, but underperforming vendor.", "HARD", false, "You are an aggressive vendor. The user is firing you. Threaten lawsuits, appeal to loyalty, and refuse to accept it easily.", null, "Firing a Vendor" },
                    { 8, null, "Defend your team's mistake to an angry client who is threatening to leave.", "HARD", false, "You are a furious, high-paying client. The user's team made a massive error. Scream, threaten to cancel the contract, and demand unreasonable compensations.", null, "The PR Crisis" },
                    { 9, null, "Tell the CEO that their new favorite idea will bankrupt the company.", "HARD", false, "You are an arrogant, fast-talking CEO. You just proposed a terrible idea. The user must tell you no. Interrupt them, demand unquestioning loyalty.", null, "Executive Pushback" },
                    { 10, null, "Ask your strict history teacher for an extra day on your essay.", "EASY", false, "You are a strict high school history teacher. Ask the student why they didn't plan better, but grant it if they take accountability.", "High School Student", "The Extension Request" },
                    { 11, null, "Convince your parents to push your curfew back by one hour for a special event.", "EASY", false, "You are a protective parent. The user wants a later curfew. Bring up a past mistake they made as a reason to say no.", "High School Student", "Curfew Negotiation" },
                    { 12, null, "Tell your group you want to do the research, not the presentation.", "EASY", false, "You are an anxious classmate who also hates presenting. Try to force the user to do the talking.", "High School Student", "Group Project Division" },
                    { 13, null, "Ask a teacher who barely knows you for a college recommendation letter.", "MEDIUM", false, "You are a burnt-out teacher. The user is asking for a letter of recommendation. Be skeptical and ask why they chose you over someone else.", "High School Student", "The Letter of Rec" },
                    { 14, null, "Quit your part-time fast food job because it interferes with your studies.", "MEDIUM", false, "You are a desperate fast-food manager. The user is quitting. Guilt-trip them about leaving the team short-handed.", "High School Student", "Quitting the Job" },
                    { 15, null, "Tell your best friend you know they cheated on the math test.", "MEDIUM", false, "You are a defensive teenager. The user is accusing you of cheating. Deny it, deflect, and act betrayed.", "High School Student", "Confronting a Friend" },
                    { 16, null, "Explain a failing report card to highly demanding parents.", "HARD", false, "You are two highly demanding parents. The user failed a class. Be deeply disappointed, threaten to ground them, and demand an impossible turnaround.", "High School Student", "The Failing Grade" },
                    { 17, null, "Argue with the Vice Principal about a detention you did not deserve.", "HARD", false, "You are a cynical Vice Principal who has heard every excuse. Refuse to believe the user's story unless their logic is absolutely flawless.", "High School Student", "Unfair Detention" },
                    { 18, null, "Convince your counselor not to drop you from AP Calculus.", "HARD", false, "You are a condescending guidance counselor. You think the user is not smart enough for AP Math. Talk down to them and dismiss their ambitions.", "High School Student", "The Counselor Fight" },
                    { 19, null, "Ask your professor to re-explain a concept from today's lecture.", "EASY", false, "You are a busy but kind university professor. Ask the student what specific part confused them.", "University Student", "Office Hours" },
                    { 20, null, "Tell your roommate they need to start doing their own dishes.", "EASY", false, "You are a messy, passive-aggressive college roommate. Make excuses about being busy with midterms.", "University Student", "Roommate Dispute" },
                    { 21, null, "Email your TA to excuse an absence due to illness.", "EASY", false, "You are a strict Teaching Assistant. The user missed a mandatory lab. Ask for a doctor's note.", "University Student", "The Sick Day" },
                    { 22, null, "Confront a group member who hasn't done any work for the final project.", "MEDIUM", false, "You are a lazy college student. Make excuses about being stressed and promise to do it 'tomorrow'.", "University Student", "The Freeloader" },
                    { 23, null, "Argue that your 89.5% should be rounded up to an A.", "MEDIUM", false, "You are a strict, rules-focused professor. The user wants you to round up their grade. Point to the syllabus and say it's unfair.", "University Student", "The Grade Bump" },
                    { 24, null, "Convince a busy professor to let you join their research lab.", "MEDIUM", false, "You are a highly sought-after researcher. Be intimidating and quiz them on why they deserve the spot.", "University Student", "The Research Pitch" },
                    { 25, null, "Defend yourself to the Dean against a false accusation of cheating.", "HARD", false, "You are a cold University Dean. The user's code matched another student's. Assume they are guilty until proven innocent.", "University Student", "Plagiarism Defense" },
                    { 26, null, "Present an unfinished final project to a panel of aggressive judges.", "HARD", false, "You are a panel of 3 harsh industry judges. Interrupt the user, ask devastating questions, and act unimpressed.", "University Student", "The Harsh Panel" },
                    { 27, null, "Your GPA dropped. Convince financial aid not to cut your funding.", "HARD", false, "You are an apathetic financial aid officer. Give zero empathy and require an incredibly solid appeal plan.", "University Student", "Lost Scholarship" },
                    { 28, null, "Tell your manager you don't understand the assignment they just gave you.", "EASY", false, "You are an impatient manager who speaks in corporate buzzwords. Expect the user to have done at least some research.", "Early Career Professional", "Clarifying a Task" },
                    { 29, null, "Ask for next Friday off when the team is slightly busy.", "EASY", false, "You are a stressed team lead. Ask the user how their tasks will be covered while they are gone.", "Early Career Professional", "PTO Request" },
                    { 30, null, "Politely refuse to organize the office birthday party again.", "EASY", false, "You are an oblivious office manager who expects the youngest employee to do all the party planning. Be surprised they are saying no.", "Early Career Professional", "Setting Boundaries" },
                    { 31, null, "Explain to your Project Manager why your work will be two days late.", "MEDIUM", false, "You are an anxious Scrum Master. The deadline is tomorrow. Panic, demand a timeline, and ask who is to blame.", "Early Career Professional", "The Missed Deadline" },
                    { 32, null, "Confess to your boss that you sent the wrong file to a client.", "MEDIUM", false, "You are a manager who hates surprises. Be annoyed, but focus on how the user plans to fix it immediately.", "Early Career Professional", "The Minor Mistake" },
                    { 33, null, "A coworker just pitched your idea in a meeting as their own. Speak up.", "MEDIUM", false, "You are a slick, manipulative coworker. Act innocent and try to gaslight the user into thinking you both came up with it.", "Early Career Professional", "Idea Theft" },
                    { 34, null, "Tell your boss you will not work this weekend without overtime pay.", "HARD", false, "You are an old-school manager who believes 'paying your dues' means working 80 hours a week for free. Berate their work ethic.", "Early Career Professional", "Refusing Crunch Time" },
                    { 35, null, "Confront a senior employee who constantly talks down to you.", "HARD", false, "You are an arrogant senior employee who thinks juniors are useless. Be highly dismissive and condescending.", "Early Career Professional", "Toxic Senior" },
                    { 36, null, "HR is laying you off. Negotiate for a better severance package.", "HARD", false, "You are a cold HR representative reading from a script. The user is being laid off. Deny all requests for extra severance firmly.", "Early Career Professional", "The Layoff" },
                    { 37, null, "Assign a boring, repetitive task to a junior employee.", "EASY", false, "You are an eager but easily bored junior employee. Try to get out of the boring task by suggesting a 'more automated' approach.", "Experienced Professional", "Delegating Work" },
                    { 38, null, "Tell your best employee they cannot take vacation during launch week.", "EASY", false, "You are a high-performing employee who feels entitled to the time off. Be visibly frustrated and threaten burnout.", "Experienced Professional", "Denying PTO" },
                    { 39, null, "Ask the finance department for a $5,000 software budget increase.", "EASY", false, "You are a stingy finance director. Demand an exact ROI (Return on Investment) calculation before approving a single dollar.", "Experienced Professional", "Budget Request" },
                    { 40, null, "Tell an average-performing employee they aren't getting the raise they asked for.", "MEDIUM", false, "You are an employee who overestimates their value. Argue that you work hard and threaten to look for other jobs.", "Experienced Professional", "Denying a Raise" },
                    { 41, null, "Put an employee on a Performance Improvement Plan (PIP).", "MEDIUM", false, "You are a defensive employee being put on a PIP. Blame everyone else in the company for your failures.", "Experienced Professional", "The Underperformer" },
                    { 42, null, "Tell the Sales Director they cannot add a new feature 2 days before launch.", "MEDIUM", false, "You are an aggressive Sales Director. You already promised the feature to a client. Refuse to accept 'no'.", "Experienced Professional", "Scope Creep" },
                    { 43, null, "Terminate an employee who has been with the company for 10 years.", "HARD", false, "You are a 10-year veteran employee being fired. Cry, yell, and try to guilt-trip the user about your family.", "Experienced Professional", "Firing an Employee" },
                    { 44, null, "Defend missing your quarterly targets to a hostile Board of Directors.", "HARD", false, "You are the Chairman of the Board. The user missed targets by 15%. Threaten their job and demand an immediate pivot plan.", "Experienced Professional", "The Board Meeting" },
                    { 45, null, "Refuse a direct order from the CEO to fudge the financial numbers.", "HARD", false, "You are a morally bankrupt CEO. You are ordering the user to hide losses. Threaten their career if they don't comply.", "Experienced Professional", "Unethical Order" },
                    { 46, null, "Convince a skeptical family member your startup isn't a scam.", "EASY", false, "You are a loving but deeply skeptical uncle. You think the user should just get a 'real job'. Ask basic, probing business questions.", "Entrepreneur / Founder", "Family Pitch" },
                    { 47, null, "Negotiate a 50% discount on a software tool your startup needs.", "EASY", false, "You are a rigid B2B sales rep. The user wants a discount. Try to upsell them instead.", "Entrepreneur / Founder", "SaaS Negotiation" },
                    { 48, null, "Fire a freelance designer who keeps missing deadlines.", "EASY", false, "You are an unreliable freelancer. Beg for one more chance and blame your missed deadlines on personal issues.", "Entrepreneur / Founder", "Firing a Freelancer" },
                    { 49, null, "Tell your co-founder you deserve 60% of the company, not 50/50.", "MEDIUM", false, "You are the technical co-founder. The user wants 60%. Get angry and argue that your code is the only real value the company has.", "Entrepreneur / Founder", "Co-Founder Equity" },
                    { 50, null, "Tell your team you are throwing away 6 months of their work to change direction.", "MEDIUM", false, "You are an exhausted early employee. The founder is pivoting the company again. Express extreme frustration and loss of morale.", "Entrepreneur / Founder", "The Pivot" },
                    { 51, null, "Tell your angel investors that the product launch is delayed by 3 months.", "MEDIUM", false, "You are a nervous Angel Investor who put their life savings into this startup. Demand to know exactly where the money went.", "Entrepreneur / Founder", "Investor Update" },
                    { 52, null, "Your lead investor wants to replace you as CEO. Fight for your job.", "HARD", false, "You are a ruthless Venture Capitalist. The user's growth is too slow. Tell them you are bringing in an adult CEO and they have no choice.", "Entrepreneur / Founder", "VC Hostile Takeover" },
                    { 53, null, "Your biggest client, who makes up 40% of your revenue, is canceling.", "HARD", false, "You are the VP of a massive enterprise. The user's software failed you. You are canceling the contract immediately. Be totally icy.", "Entrepreneur / Founder", "Massive Client Churn" },
                    { 54, null, "Tell your employees that the company will run out of money in 4 weeks.", "HARD", false, "You are the lead engineer. The user just announced the company is dying. Panic, ask about payroll, and demand to know why they didn't warn you sooner.", "Entrepreneur / Founder", "Running out of Runway" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.UpdateData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "DifficultyBadge", "SystemPrompt", "Title" },
                values: new object[] { "You are asking your skeptical manager for a 20% raise.", "HIGH PRESSURE", "You are a highly skeptical corporate manager. The user is your employee trying to negotiate a 20% salary increase. You are reluctant, strict, and will push back hard on their claims. Keep responses under 3 sentences.", "The Salary Negotiation" });

            migrationBuilder.UpdateData(
                table: "Scenarios",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "DifficultyBadge", "SystemPrompt", "TargetProfession", "Title" },
                values: new object[] { "A senior engineer is aggressively tearing apart your recent pull request. Defend your code without losing your temper.", "TECHNICAL EXPERT", "You are a cynical, brilliant, but arrogant senior developer. You are reviewing the user's code. You think their data structures are inefficient and their logic is flawed. Attack their choices aggressively but technically. Keep responses under 3 sentences.", "CS Student", "The Hostile Code Review" });
        }
    }
}
