using ST10444262_Part3.Backend.Chatbot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST10444262_Part3.Backend.ChatBot_Responses
{
    internal static class Response
    {

        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Stores 5 output messages to re-prompt the user
        /// </summary>
        // read only list to store 5 output messages to re-prompt the user
        public static IReadOnlyList<string> RePromptUserOutput = new List<string>
        {
            "\n Anything else you’re wondering about?\n",
            "\n Got another question for me?\n",
            "\n Need help with anything else?\n",
            "\n Wanna keep going or call it a day?\n",
            "\n Shoot if you’ve got more questions — I’m here!\n"
        };

        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Stores 5 output messages for unrecognised input
        /// </summary>
        // read only list to store 5 output messages
        public static IReadOnlyList<string> UserOutput = new List<string>
        {
            "\n I'm not sure I understand that. Could you rephrase?\n",
            "\n Hmm... that doesn't seem familiar. Try asking in a different way!\n",
            "\n I'm still learning! Can you clarify what you mean?\n",
            "\n That one's a mystery to me. Maybe try something else?\n",
            "\n Oops! I don’t quite get that. Let's try again!\n"
        };

        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Stores 5 output messages for null inputs
        /// </summary>
        // read only list to store 5 output messages
        public static IReadOnlyList<string> NullOutput = new List<string>
        {
            "\n Oops! It looks like you didn't enter anything. Try again!\n",
            "\n Hmm... I was expecting something. Give it another shot!\n",
            "\n Silence is golden, but I still need some input!\n",
            "\n Nothing entered? Let's fix that—type something in!\n",
            "\n Looks like you missed a spot! Please provide some input.\n"
        };

        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// PhishingResponses store all the relevant responses if the correct input is found
        /// </summary>
        public static readonly Dictionary<string, string> PhishingResponses = new Dictionary<string, string>
        {
            {
                "what is phishing",
                "Phishing is a cyber attack where attackers trick you into revealing personal information by pretending to be someone you trust."
            },
            {
                "how do i spot a phishing email",
                "Look for poor grammar, urgent requests, unfamiliar links, or suspicious attachments. Always verify the sender."
            },
            {
                "what should i do if i receive a phishing email",
                "Do not click any links. Report it to your IT team or email provider and delete the message."
            },
            {
                "can phishing happen outside of email",
                "Yes, phishing can occur via text messages (smishing), phone calls (vishing), or even fake websites."
            },
            {
                "why is phishing dangerous",
                "Phishing can lead to identity theft, financial loss, or unauthorized access to sensitive accounts."
            }
        };

        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// SafePasswordResponses store all the relevant responses if the correct input is found
        /// </summary>
        public static readonly Dictionary<string, string> SafePasswordResponses = new Dictionary<string, string>
        {
            {
                "what makes a password strong",
                "A strong password is long (at least 12 characters), uses upper and lower case letters, numbers, and symbols."
            },
            {
                "should i reuse passwords",
                "Never reuse passwords across multiple sites. If one gets hacked, all your accounts are vulnerable."
            },
            {
                "how can i remember all my passwords",
                "Use a password manager. It stores and encrypts your passwords securely."
            },
            {
                "is it safe to write down passwords",
                "Not really. If you must write them down, store them in a locked, secure location—not on sticky notes!"
            },
            {
                "how often should i change my password",
                "Change them regularly, especially if you suspect a breach. Every 3–6 months is a good rule of thumb."
            }
        };

        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// SuspiciousLinksResponses store all the relevant responses if the correct input is found
        /// </summary>
        public static readonly Dictionary<string, string> SuspiciousLinkResponses = new Dictionary<string, string>
        {
            {
                "how do i know if a link is safe to click",
                "Hover over the link to preview the full URL. Check for strange spellings or unfamiliar domains."
            },
            {
                "what is a suspicious url",
                "It's a URL that looks odd, has strange characters, or mimics a known website (e.g., go0gle.com instead of google.com)."
            },
            {
                "can a link look safe but still be dangerous",
                "Absolutely. Links can be masked to look safe but lead to malicious sites. Always verify before clicking."
            },
            {
                "how can i preview a link without clicking it",
                "On desktop, hover your cursor over the link to see the real URL in the browser's status bar."
            },
            {
                "what happens if i click a malicious link",
                "You could download malware, give up personal info, or be redirected to phishing sites. Close it and scan your system immediately."
            }
        };

        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// keywordResponses store all the relevant Keyword responses if the correct input is found
        /// </summary>
        public static readonly Dictionary<string, List<string>> keywordResponses = new Dictionary<string, List<string>>
        {
            ["keylogger"] = new List<string>
            {
                "a keylogger is a type of malware that records every keystroke you type, often used to steal passwords or sensitive info.",
                "if you suspect a keylogger, run a full antivirus scan and avoid typing personal data until you're sure you're clean.",
                "keyloggers can be hardware or software-based. always be cautious when using public or shared computers.",
                "using two-factor authentication can reduce the damage even if a keylogger steals your password.",
                "never download unknown programs or open suspicious attachments — they’re a common way keyloggers sneak in."
            },

            ["trojan horse"] = new List<string>
            {
                "a trojan horse is malware disguised as a legit program — it tricks you into installing it, then causes harm.",
                "unlike viruses, trojans don’t replicate. they rely on users to install them, often by hiding in fake downloads or email attachments.",
                "trojans can give hackers control of your computer, steal data, or open backdoors for more malware.",
                "don’t install cracked software or shady apps — they’re a classic trojan delivery method.",
                "keep your antivirus updated and be cautious with files from unknown sources to avoid trojans."
            },

            ["adware"] = new List<string>
            {
                "adware is software that shows unwanted ads, often slowing down your computer and tracking your activity.",
                "while not always harmful, some adware can be intrusive or even lead to malicious sites.",
                "adware often comes bundled with free software — always choose “custom install” and uncheck extras.",
                "use adware removal tools or your antivirus program to scan and clean up infections.",
                "if you’re seeing pop-ups everywhere, even when offline — adware might be the culprit."
            },

            ["smishing"] = new List<string>
            {
                "smishing is phishing via sms — attackers try to trick you into clicking a malicious link or giving away info.",
                "common smishing messages pretend to be banks, delivery services, or even government agencies.",
                "never click links in texts from unknown numbers — go directly to the official website instead.",
                "smishing often creates urgency, like “your account is locked!” — don’t fall for it.",
                "report smishing texts to your mobile provider or relevant authority — and delete them."
            },

            ["vishing"] = new List<string>
            {
                "vishing is voice phishing — attackers call pretending to be from your bank, tech support, or another trusted source.",
                "they might ask for personal info or try to get you to install software — always verify who’s calling.",
                "real companies won’t ask for passwords or security codes over the phone. hang up if it feels suspicious.",
                "scammers may spoof caller ids to look legit — don’t trust the number alone.",
                "if you're unsure, hang up and call the official number listed on the company’s website."
            },

            ["ransomware"] = new List<string>
            {
                "ransomware locks or encrypts your files and demands payment to unlock them — usually in cryptocurrency.",
                "paying the ransom doesn’t guarantee your files will be restored — and encourages more attacks.",
                "the best defense is regular backups and not clicking on suspicious links or attachments.",
                "ransomware often spreads through phishing emails or compromised websites.",
                "if you’re hit by ransomware, disconnect from the network immediately and contact your it/security team."
            }
        };
        //------------------------------------------------------------------------------------------//

        /// <summary>
        /// Positive Keywords for sentient detection
        /// </summary>
        public static readonly List<string> PositiveKeywords = new()
        {
            "great", "awesome", "good", "cool", "nice", "helpful", "happy", "excited", "love"
        };

        /// <summary>
        /// Negative Keywords for sentient detection
        /// </summary>
        public static readonly List<string> NegativeKeywords = new()
        {
            "not working", "hate", "frustrated", "useless", "bad", "annoying", "confused", "angry", "scared"
        };
        //------------------------------------------------------------------------------------------//
        /// <summary>
        /// Sentiment-based responses (multiple variations for variety).
        /// </summary>
        public static readonly Dictionary<string, List<string>> SentimentResponses = new()
        {
            ["positive"] = new List<string>
            {
                "I'm glad to hear that! 😊",
                "That’s wonderful to hear! 😄",
                "Awesome! Thanks for sharing that! 🌟",
                "That’s great news! 👏",
                "I’m happy you’re feeling that way! 😃"
            },
            ["negative"] = new List<string>
            {
                "I'm sorry you're feeling that way. Let me try to help. 🙁",
                "That sounds tough… I’m here to help however I can. 💙",
                "I’m really sorry to hear that. You’re not alone. 🌱",
                "That must be hard — I’m here for you. 🫂",
                "I understand, and I’m here to support you. 🌦️"
            },
            ["neutral"] = new List<string>
            {
                "" // No extra response for neutral sentiment
            }
        };

    }
}
//---------------------END OF FILE------------------------------------------------------------------//