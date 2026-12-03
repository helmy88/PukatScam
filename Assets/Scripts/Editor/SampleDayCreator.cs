using System.Collections.Generic;
using PukatScam.Data;
using UnityEditor;
using UnityEngine;

namespace PukatScam.EditorTools
{
    /// <summary>
    /// Creates (or updates) the sample Day 1 messages and deck in Assets/Data/Day1.
    /// Safe to run again: existing assets are overwritten in place, so references stay valid.
    /// </summary>
    public static class SampleDayCreator
    {
        private const string Folder = "Assets/Data/Day1";
        private const string DeckPath = Folder + "/Day1Deck.asset";
        public const string CatalogPath = "Assets/Data/DayCatalog.asset";

        /// <summary>Days listed on Pilih Hari. Days without a deck show as locked.</summary>
        private const int ListedDays = 5;

        [MenuItem("Pukat Scam/Create Sample Day 1")]
        public static void CreateSampleDay1()
        {
            EnsureFolder(Folder);

            var deck = LoadOrCreate<DayDeck>(DeckPath);
            deck.messages.Clear();

            foreach (var def in Day1Messages())
            {
                var msg = LoadOrCreate<ScamMessage>($"{Folder}/{def.assetName}.asset");
                msg.channel = def.channel;
                msg.sender = def.sender;
                msg.timeText = def.timeText;
                msg.body = def.body;
                msg.link = def.link ?? string.Empty;
                msg.isScam = def.isScam;
                msg.redFlags = def.flags;
                EditorUtility.SetDirty(msg);

                WarnOnMissingHighlights(msg);
                deck.messages.Add(msg);
            }

            EditorUtility.SetDirty(deck);
            UpdateCatalog(deck);
            AssetDatabase.SaveAssets();
            Debug.Log($"Pukat Scam: created {deck.messages.Count} Day 1 messages, {DeckPath} and {CatalogPath}.", deck);
        }

        /// <summary>
        /// Sets Day 1 in the catalog and makes sure Days 2..ListedDays exist (locked, no deck).
        /// Other days are left as they are, so decks added later by hand are kept.
        /// </summary>
        private static void UpdateCatalog(DayDeck day1Deck)
        {
            var catalog = LoadOrCreate<DayCatalog>(CatalogPath);
            for (int n = 1; n <= ListedDays; n++)
            {
                if (catalog.GetDay(n) == null) catalog.days.Add(new DayInfo { dayNumber = n });
            }
            var day1 = catalog.GetDay(1);
            day1.locationName = "Kuala Sepetang";
            day1.deck = day1Deck;
            catalog.days.Sort((a, b) => a.dayNumber.CompareTo(b.dayNumber));
            EditorUtility.SetDirty(catalog);
        }

        private static List<MessageDef> Day1Messages() => new List<MessageDef>
        {
            new MessageDef("01_PosLaju_Scam", MessageChannel.SMS, "+60 11-0000 4471", "9:12 pg",
                "POS LAJU: Bungkusan anda TERTAHAN di gudang kami. Sila jelaskan caj alamat RM1.50 dalam masa 24 jam atau bungkusan akan dipulangkan:",
                "http://poslaju-my.delivery-cek.com/bayar", true,
                Flag("+60 11-0000 4471", "Nombor telefon biasa, bukan nama rasmi syarikat."),
                Flag("dalam masa 24 jam", "Mendesak supaya kau tak sempat fikir."),
                Flag("poslaju-my.delivery-cek.com", "Domain pelik. Laman rasmi Pos ialah pos.com.my.")),

            new MessageDef("02_KerjaSambilan_Scam", MessageChannel.WhatsApp, "HR Shopee (Kerja Sambilan)", "10:05 pg",
                "Tahniah! Anda terpilih untuk kerja sambilan. Hanya LIKE video dan dapat RM50-RM300 sehari. Deposit RM30 untuk aktifkan akaun.",
                null, true,
                Flag("terpilih", "Kau tak pernah memohon."),
                Flag("RM50-RM300 sehari", "Terlalu senang untuk jadi betul."),
                Flag("Deposit RM30", "Kerja sebenar tak minta kau bayar dulu.")),

            new MessageDef("03_LHDN_Scam", MessageChannel.Emel, "LHDN Bayaran Balik <refund@lhdn-gov.top>", "11:20 pg",
                "Anda layak menerima bayaran balik cukai RM842.60. Sahkan butiran bank anda sebelum 5 petang ini.",
                "http://lhdn-gov.top/refund", true,
                Flag("lhdn-gov.top", "Domain kerajaan berakhir dengan .gov.my."),
                Flag("Sahkan butiran bank", "Agensi tak minta butiran bank melalui pautan."),
                Flag("sebelum 5 petang ini", "Tarikh akhir palsu untuk buat kau panik.")),

            new MessageDef("04_Maybank_Genuine", MessageChannel.SMS, "MAYBANK", "12:47 tgh",
                "RM45.90 dibelanjakan di GRABFOOD dengan kad berakhir 4417. Jika bukan anda, hubungi nombor di belakang kad anda.",
                null, false),

            new MessageDef("05_Mak_Genuine", MessageChannel.WhatsApp, "Mak", "1:30 ptg",
                "Mak dah sampai rumah. Jangan lupa makan ya.",
                null, false),

            new MessageDef("06_PDRM_Scam", MessageChannel.SMS, "Pegawai PDRM Bukit Aman (+60 3-0000 1029)", "2:15 ptg",
                "Akaun bank anda dikaitkan dengan kes pengubahan wang haram. Jangan beritahu sesiapa. Hubungi pegawai kami segera.",
                null, true,
                Flag("Jangan beritahu sesiapa", "Polis sebenar tak suruh kau rahsiakan."),
                Flag("pengubahan wang haram", "Ugutan untuk menakutkan."),
                Flag("Hubungi pegawai kami segera", "Desakan – semak sendiri dengan balai polis.")),

            new MessageDef("07_Aiman_Scam", MessageChannel.WhatsApp, "Aiman (kawan sekelas)", "3:02 ptg",
                "Bro ni nombor baru aku. Boleh pinjam RM200 kejap? Esok aku bayar. Transfer ke akaun ni ya.",
                null, true,
                Flag("nombor baru", "Sahkan dengan call nombor lama dia."),
                Flag("pinjam RM200 kejap", "Minta duit segera."),
                Flag("akaun ni", "Akaun nama orang lain.")),

            new MessageDef("08_Akademik_Genuine", MessageChannel.Emel, "Pejabat Akademik USAS <akademik@usas.edu.my>", "3:40 ptg",
                "Peringatan: Pendaftaran kursus Semester 2 dibuka sehingga 15 Januari melalui portal pelajar.",
                null, false),

            new MessageDef("09_TNG_Scam", MessageChannel.SMS, "TNG eWallet", "4:18 ptg",
                "Akaun TNG anda akan DIBEKUKAN. Log masuk untuk sahkan identiti:",
                "http://tng-ewallet.verify-my.xyz", true,
                Flag("DIBEKUKAN", "Huruf besar untuk takutkan kau."),
                Flag("Log masuk untuk sahkan", "Jangan log masuk melalui pautan SMS."),
                Flag("verify-my.xyz", "Bukan domain rasmi Touch 'n Go.")),

            new MessageDef("10_Shopee_Genuine", MessageChannel.SMS, "Shopee", "5:05 ptg",
                "Pesanan 2412XK7 anda telah dihantar. Semak status dalam aplikasi Shopee.",
                null, false),
        };

        private static RedFlag Flag(string highlightText, string explanation) =>
            new RedFlag { highlightText = highlightText, explanation = explanation };

        private static void WarnOnMissingHighlights(ScamMessage msg)
        {
            foreach (var match in RedFlagLocator.Locate(msg))
            {
                if (!match.Found)
                    Debug.LogWarning($"{msg.name}: red flag text \"{match.Flag.highlightText}\" not found in sender, body or link.", msg);
            }
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            int slash = path.LastIndexOf('/');
            string parent = path.Substring(0, slash);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, path.Substring(slash + 1));
        }

        private readonly struct MessageDef
        {
            public readonly string assetName;
            public readonly MessageChannel channel;
            public readonly string sender;
            public readonly string timeText;
            public readonly string body;
            public readonly string link;
            public readonly bool isScam;
            public readonly List<RedFlag> flags;

            public MessageDef(string assetName, MessageChannel channel, string sender, string timeText,
                              string body, string link, bool isScam, params RedFlag[] flags)
            {
                this.assetName = assetName;
                this.channel = channel;
                this.sender = sender;
                this.timeText = timeText;
                this.body = body;
                this.link = link;
                this.isScam = isScam;
                this.flags = new List<RedFlag>(flags);
            }
        }
    }
}
