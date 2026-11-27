using ArtificialssDemo.Models;

namespace ArtificialssDemo.Services;

/// <summary>
/// In-memory content whose structure mirrors the artificialss.ai navigation:
/// area (tab) → sub-section (category) → product, service, guide or course (offering).
/// All copy is taken from the public site; prices appear only where the site publishes them.
/// </summary>
public sealed class MockCatalogService : ICatalogService
{
    static readonly Color Green = Color.FromArgb("#357E63");
    static readonly Color Plum = Color.FromArgb("#82357C");
    static readonly Color Orange = Color.FromArgb("#F85E12");
    static readonly Color Mint = Color.FromArgb("#58BC98");
    static readonly Color Brown = Color.FromArgb("#574A40");
    static readonly Color Clay = Color.FromArgb("#A07860");

    readonly Dictionary<string, MenuSection> _sections;
    readonly Dictionary<string, Category> _categories;
    readonly Dictionary<string, Offering> _offerings;
    readonly Dictionary<string, List<string>> _categoryItems;

    public MockCatalogService()
    {
        var sections = new List<MenuSection>
        {
            new("portfolio", "Portfolio",
                "The applications we build, and the reasons we build them. Each one targets a real problem we have encountered up close.",
                "Search all products",
            [
                new("portfolio-papasar", "portfolio", "Papasar.cr", "Free Standardized Test and university-admission preparation for Costa Rican students.", "🎓", Green),
                new("portfolio-leyreal", "portfolio", "LeyReal system", "Free AI legal review and document scanning under Costa Rican law.", "⚖️", Plum),
                new("portfolio-lettras", "portfolio", "The Lettras system", "Puzzles that respect every letter — two products built on one Rust engine.", "🔤", Orange),
                new("portfolio-cryptoally", "portfolio", "The CryptoAlly system", "Live, free portfolio tracking for cryptocurrency and equities.", "📈", Mint),
                new("portfolio-conservation", "portfolio", "Conservation Platform", "Bee and land conservation, made auditable.", "🐝", Brown),
                new("portfolio-linguistic", "portfolio", "Linguistic Audit", "Style, standards, and document modernization for companies and institutions.", "📝", Clay),
                new("portfolio-data", "portfolio", "Data Engineering", "Reverse-engineering and structuring public data at scale.", "🗂️", Green),
            ]),
            new("software", "Software Solutions",
                "Build Smarter, Ship Faster — software engineering powered by AI, so you focus on the vision and we handle the code.",
                "Search all solutions",
            [
                new("software-ai", "software", "Powered by AI", "Product design, application modernization and data engineering with applied AI.", "⚡", Green),
                new("software-sessions", "software", "Agentic AI Quick Sessions", "Rapid-start sessions using AI-accelerated development.", "🤖", Plum),
                new("software-opensource", "software", "Open-Source Showcase", "Public, MIT-licensed repos demonstrating the architecture and code quality we deliver.", "🧩", Orange),
                new("software-engagement", "software", "Engagement Models", "Transparent pricing, zero overhead — senior talent at a fraction of the cost.", "🤝", Mint),
                new("software-rnd", "software", "On-Course Investigations", "Active R&D in multiplatform development and decentralized finance in gaming.", "🧪", Brown),
            ]),
            new("legal", "Legal Advisory",
                "Your Legal Partner in Costa Rica. End-to-end legal advisory for individuals, investors, and businesses.",
                "Search all legal topics",
            [
                new("legal-calls", "legal", "Legal advisory calls", "Answers to any question about the Costa Rican legal system on a one-on-one call.", "📞", Green),
                new("legal-leyreal", "legal", "Leyreal.com — free app", "Know your legal standing — for free. Look up laws and scan documents with AI.", "⚖️", Plum),
                new("legal-help", "legal", "How We Can Help", "Whether you're relocating, investing, or growing a business in Costa Rica.", "🏛️", Orange),
                new("legal-residency", "legal", "Residency Pathways", "2026–2027 guide: six legal routes to residency — from retirees to digital nomads.", "🛂", Mint),
                new("legal-guide", "legal", "Residency essentials", "Requirements, costs, CCSS, processing times and the path to citizenship.", "📘", Brown),
            ]),
            new("academy", "Academy",
                "Learn AI That Actually Works. Practical AI workshops and programs for educators, professionals, and developers.",
                "Search all courses",
            [
                new("academy-educators", "academy", "Educators & Students", "Practical skills plus the critical-thinking frameworks to stay in control.", "🍎", Green),
                new("academy-technical", "academy", "Context, Coding & Workflow", "For developers and power users ready to stop writing every line.", "💻", Plum),
                new("academy-inclusive", "academy", "Inclusive Language", "For formal settings — based on the UCR Guide (CIEM 2025).", "🗣️", Orange),
                new("academy-free", "academy", "Free resources", "Free platforms for students and teachers.", "🎁", Mint),
            ]),
        };
        _sections = sections.ToDictionary(s => s.Key);
        _categories = sections.SelectMany(s => s.Categories).ToDictionary(c => c.Id);

        var offerings = BuildOfferings();
        _offerings = offerings.ToDictionary(o => o.Id);

        // Primary membership comes from Offering.CategoryId; some items also appear in a second category.
        _categoryItems = _categories.Keys.ToDictionary(k => k, _ => new List<string>());
        foreach (var o in offerings) _categoryItems[o.CategoryId].Add(o.Id);
        _categoryItems["legal-leyreal"].Insert(0, "leyreal-com");
        _categoryItems["legal-leyreal"].Insert(1, "leyreal-api");
        _categoryItems["academy-free"].AddRange(["papasar", "lettras-org"]);
        _categoryItems["software-opensource"].InsertRange(0, ["lettras-sdk", "cryptoally-api"]);
    }

    static List<Offering> BuildOfferings() =>
    [
        // ───────────── Portfolio · Papasar.cr ─────────────
        new("papasar", "portfolio-papasar", "Papasar.cr", "Product",
            "Practice platform for Costa Rican students preparing for public university entrance exams and final grades — play with friends.",
            "Papasar.cr aligns directly with the Costa Rican curriculum — the MEP Standardized Tests (9° and 11°) and the admissions tests for Costa Rica's five public universities: UCR, TEC, UNA, UTN, and UNED. Now live: a directory of 270+ university careers, a full profile for each university, and five-year historical cutoff-score comparisons. Free for every student. Available on iOS, Android, and the web.",
            ["KMM", "Android", "iOS", "Web", "Next.js", "Supabase", "Compose Multiplatform", "Firebase", "Vercel", "Higher Education", "Multiplayer", "Gamification"],
            "Open Beta",
            ["Practice real exam questions", "Explore careers & universities", "Calculate your admission score", "AI-powered, gamified, and multiplayer"],
            Url: "https://papasar.cr"),
        new("papasar-tests", "portfolio-papasar", "Pruebas Estandarizadas and university admissions", "Feature",
            "Practice modules for the 9° and 11° Standardized Tests and university admissions tests.",
            "Practice modules covering the 9° and 11° Standardized Tests, and the admissions tests of UCR, TEC, UNA and UTN — built from hundreds of Spanish-language questions modeled on real Costa Rican exams.",
            ["iOS", "Android", "Web"], "Open Beta"),
        new("papasar-directory", "portfolio-papasar", "Careers & university directory", "Feature",
            "270+ university careers across UCR, TEC, UNA, UTN, and UNED.",
            "270+ university careers across UCR, TEC, UNA, UTN, and UNED — each with degree plan, historical cutoff score, campus locations, and official links. Plus a full profile per university: history, enrollment, tuition, scholarships, and admissions process.",
            ["iOS", "Android", "Web"], "Open Beta"),
        new("papasar-cutoffs", "portfolio-papasar", "Historical Cutoff Scores", "Feature",
            "A five-year comparison of cutoff scores for every career at UCR, UNA, and TEC.",
            "A five-year comparison of cutoff scores for every career at UCR, UNA, and TEC — so you know exactly what score you need and how competition for your seat has shifted year to year.",
            ["iOS", "Android", "Web"], "Open Beta"),
        new("papasar-calculator", "portfolio-papasar", "Admission calculator", "Feature",
            "Calculate your nota de presentación and estimated nota de admisión.",
            "Calculate your nota de presentación and estimated nota de admisión for UCR, UNA, and TEC using each university's real published weighting formula, plus a career-outlook indicator showing how many careers your estimated score would clear.",
            ["iOS", "Android", "Web"], "Open Beta"),

        // ───────────── Portfolio · LeyReal ─────────────
        new("leyreal-com", "portfolio-leyreal", "Leyreal.com", "Product",
            "Free, open-access Costa Rican law platform: browse the public law database, look up norms in plain language and scan documents with AI.",
            "Leyreal.com is our free, open-access legal companion for Costa Rica, now in live beta. Look up laws in plain language, browse the public law database, build on the official LeyReal API (leyreal.dev), and scan contracts and documents so AI can flag risky clauses.",
            ["Next.js 16", "React 19", "TypeScript", "Tailwind CSS", "Neon Postgres", "Upstash", "PDF.js", "Tesseract OCR", "Vercel", "Firebase Analytics"],
            "Live Beta",
            ["Document scanning", "Plain-language legal lookup", "Free public law database & registry", "Multilingual API (English, Spanish & Portuguese)"],
            Url: "https://www.leyreal.com/"),
        new("leyreal-api", "portfolio-leyreal", "LeyReal API", "API",
            "Structured Costa Rican legislation — full text, relations and classification — as REST/JSON.",
            "The official LeyReal API: structured Costa Rican legislation — full text, relations and classification — as REST/JSON, in English, Spanish and Portuguese. Built in Rust. Official API: structured legal data for developers and researchers.",
            ["Rust", "REST / JSON", "Vercel Rust runtime", "Neon Postgres", "HKDF + Feistel opaque IDs", "Multilingual"],
            "Live Beta",
            Url: "https://www.leyreal.dev/"),

        // ───────────── Portfolio · Lettras ─────────────
        new("lettras-org", "portfolio-lettras", "Lettras.org", "Product",
            "Free word-search maker and Unicode text styles in six languages that keep every native letter and accent — Ñ, Ç, ẞ.",
            "Lettras is a free puzzle site and developer toolkit in six languages: Spanish, English, Portuguese, French, German and Italian. Every puzzle keeps the native letters of its language — Ñ, Ç, ẞ and every accent — one letter per cell. Teachers, authors and families make a word search in seconds, and developers get the same engine as an npm library, a Kotlin library and an MCP server.",
            ["Next.js 16", "React 19", "TypeScript", "Tailwind CSS v4", "next-intl (6 languages)", "Rust engine in WebAssembly", "Supabase Postgres", "Vercel", "Education", "Free"],
            "Live · Free",
            ["Word-search generator", "Social Media Styles — 22 standard Unicode text styles", "Free for teachers: no sign-up and no watermark", "Safe by design: a blocklist of about 30,000 unwanted words", "Free developer SDK"],
            Url: "https://www.lettras.org/"),
        new("lettras-sdk", "portfolio-lettras", "lettras-sdk · MCP", "Open source",
            "One compiled Rust engine that runs locally as an npm library, a Kotlin library and an MCP server.",
            "Public developer package: one compiled Rust engine that runs locally as an npm library, a Kotlin library and an MCP server, so apps and AI agents can create word searches and write text in Unicode styles.",
            ["Rust", "WebAssembly", "wasm-bindgen", "MCP", "npm", "Kotlin", "Open Source"],
            "MIT wrapper",
            Url: "https://github.com/Artificialss/lettras-sdk"),

        // ───────────── Portfolio · CryptoAlly ─────────────
        new("cryptoally-dev", "portfolio-cryptoally", "CryptoAlly.dev", "Product",
            "Live, free wallet, cryptocurrency and equity tracker. Multi-chain support, real-time markets, smart alerts.",
            "CryptoAlly is a public, real-time wallet, cryptocurrency, and equity tracker, built native on Android and iOS with Kotlin Multiplatform, and on the web (including the API developer site) with Rust and Dioxus, server-rendered so every asset page in the database can be found by search engines. Track wallets across 21 blockchains, trace whale and insider wallets, and set smart alerts — all on free, public market data. Always free to use. Currently in alpha.",
            ["Android", "iOS", "Web", "Fintech", "Crypto", "KMM", "Kotlin", "Compose Multiplatform", "Rust", "Dioxus", "Supabase", "Firebase", "Vercel", "Multi-chain"],
            "Alpha",
            ["Wallet tracking across 21 blockchains", "1,864 assets covered — crypto, stablecoins, US stocks/ETFs, commodities, and 27 international stock markets", "Whale and insider wallet tracing with smart alerts", "Live spot commodities — gold, silver, platinum, palladium", "22 live fiat currency rates", "Always free to use"],
            Url: "https://www.cryptoally.dev"),
        new("cryptoally-io", "portfolio-cryptoally", "CryptoAlly.io", "Product",
            "The free web tracker: crypto, stocks across 30+ world markets, whale wallets and AI market analysis.",
            "The free web tracker: crypto, stocks across 30+ world markets, whale wallets and AI market analysis in one dark-mode dashboard.",
            ["Next.js 15", "React 19", "TypeScript", "Chart.js", "Supabase Postgres", "Firebase Auth", "Vercel"],
            "Alpha",
            Url: "https://www.cryptoally.io"),
        new("cryptoally-api", "portfolio-cryptoally", "cryptoally-api", "Open source",
            "Our official public REST API: historical prices and catalog data for crypto, stocks and commodities.",
            "Our official CryptoAlly API — a public, open-source REST API built in Rust, serving historical price and catalog data for 1,864 assets across crypto, stablecoins, US stocks/ETFs, commodities, and 27 international stock markets.",
            ["Rust", "axum", "sqlx", "Neon Postgres", "OpenAPI", "REST API", "Open Source", "MIT"],
            "MIT license",
            Url: "https://github.com/Artificialss/cryptoally-api"),

        // ───────────── Portfolio · Conservation ─────────────
        new("antiquantum", "portfolio-conservation", "Antiquantum.eco", "Product",
            "Post-quantum cryptographic platform — entropy generation, hashing, and ESG services funding conservation in Turrialba, Costa Rica.",
            "An audit-grade platform for ecological land registries, pollinator monitoring, and corporate ESG records. Antiquantum combines banking-class post-quantum cryptography with on-site cameras and sensor hardware running AI inference at the edge — producing field data that is signed, verifiable, and tamper-evident from the moment of capture.",
            ["Post-Quantum", "Cryptography", "ESG", ".eco", "Astro", "Panda CSS", "Firebase", "EN/ES/FR/DE", "SHA-512", "Conservation"],
            "Alpha",
            ["AI-powered cameras and field hardware for in-situ ecological data", "Banking-class post-quantum signing on every record", "Secure oracles bridging field sensors to on-chain registries", "Public, real-time token usage and corporate audit dashboard"],
            Url: "https://antiquantum.eco"),
        new("marca-eco", "portfolio-conservation", "Marca.eco", "Product",
            "Eco certification platform — public registry, profiles, certificates, land records, and donor registry.",
            "Marca.eco is the platform's public-facing surface — a transparent registry of ecological parcels and binding conservation commitments. Any user can verify a parcel's protected status and the records backing it, with no account required.",
            ["Astro", "Panda CSS", "Firebase", "Supabase", ".eco", "Conservation", "Cryptography"],
            "Coming Soon",
            ["Open, public land registry", "Binding, auditable conservation commitments", "Pollinator and biodiversity network records", "No account required for verification"]),

        // ───────────── Portfolio · Linguistic Audit ─────────────
        new("ling-manuals", "portfolio-linguistic", "Inclusive-Language Manuals for Companies", "Service",
            "A custom institutional manual covering tone, terminology, examples, and edge cases.",
            "A custom institutional manual covering tone, terminology, examples, and edge cases — calibrated to your industry, audience, and existing brand voice. Delivered with an adoption guide and a quick-reference card for staff.",
            ["Style Manuals", "Inclusive Language"], "Available",
            ["Custom institutional manual", "Quick-reference card for staff", "Adoption and rollout guide"]),
        new("ling-migration", "portfolio-linguistic", "Document Migration to New Standards", "Service",
            "Documentation reviewed and rewritten to comply with your target standard — APA, ISO, inclusive language, or any style guide.",
            "Existing documentation, contracts, internal communications, and product copy reviewed and rewritten to comply with your target standard — APA, ISO, inclusive language, or any style guide you set. AI-assisted at scale for fast turnaround, attorney-reviewed wherever legal language is involved.",
            ["Document Migration", "APA", "ISO"], "Available",
            ["Bulk document rewrite", "Change report per file", "Attorney review for legal copy"]),
        new("ling-mcp", "portfolio-linguistic", "Inclusive-Language MCP (Claude / Gemini)", "Service",
            "An MCP server that applies your organization's inclusive-language manual automatically.",
            "An MCP server that plugs into Claude or Gemini and applies your organization's inclusive-language manual automatically — to drafts, emails, contracts, and product copy as they are written. Currently in active development.",
            ["MCP", "Inclusive Language"], "In development",
            ["Claude Code integration", "Gemini integration", "Custom rule sets per organization"]),

        // ───────────── Portfolio · Data Engineering ─────────────
        new("data-sourcing", "portfolio-data", "Data Engineering & Automated Data Sourcing", "Service",
            "Automated pipelines that source, structure, clean, and continuously audit data from any system.",
            "We build automated pipelines that source, structure, clean, and continuously audit data from any system — including ones with no API, such as public web and government portals — to power our AI products' grounded, citable answers.",
            ["Python", "Data Engineering", "ETL", "Web Crawling", "Data Curation"]),
        new("data-reverse", "portfolio-data", "Reverse-Engineering Legacy Systems", "Capability",
            "Mapping the structure of undocumented government and institutional systems.",
            "Mapping the structure of undocumented government and institutional systems so their public data can be accessed reliably and at scale.",
            ["Data Engineering", "Legacy Systems"]),
        new("data-crawling", "portfolio-data", "Checkpointed Relation-Graph Crawling", "Capability",
            "Traversing linked records as a graph, with resumable checkpoints.",
            "Traversing linked records as a graph, with resumable checkpoints, to collect tens of thousands of documents without gaps or duplicates.",
            ["Web Crawling", "Data Engineering"]),
        new("data-auditing", "portfolio-data", "Continuous Data Auditing", "Capability",
            "A standing rigor register that tracks defects and drift.",
            "A standing rigor register that tracks defects and drift, so datasets stay accurate as source systems change over time.",
            ["Data Curation"]),
        new("data-datasets", "portfolio-data", "Structured, Queryable Datasets", "Capability",
            "Raw public records transformed into normalized, queryable datasets.",
            "Raw public records transformed into normalized, queryable datasets ready to power search, comparison, and AI features.",
            ["Data Engineering", "ETL"]),

        // ───────────── Software · Powered by AI ─────────────
        new("sw-design", "software-ai", "AI-Powered Product Design & Prototyping", "Service",
            "Design, prototyping, and creation of systems, apps, and products with applied AI.",
            "The best products start with the right decisions — architecture, tech stack, AI adoption strategy — locked in before a single screen is built. We work alongside founders, CTOs, and product leads to make those calls, then move straight into a working prototype on whichever platform fits the product best, validated with real users in weeks, not months. You leave with an architecture recommendation, a stack decision, and a market-ready MVP or design system — one team, not a design agency plus a dev shop plus months of handoff.",
            ["Figma AI", "Google Stitch", "Claude Code", "Antigravity", "TypeScript", "Android", "iOS", "Compose Multiplatform", "Supabase / Firebase"],
            "Powered by AI",
            ["Design", "Prototyping", "MVP"]),
        new("sw-modernization", "software-ai", "AI-Driven Application Modernization", "Service",
            "Modernization and migration of systems, apps, and products with applied AI.",
            "Modernization and migration of systems, apps, and products with applied AI — native, cross-platform, or backend, whatever the stack.",
            ["Modernization", "Migration", "Legacy Systems", "Kotlin Multiplatform", "Rust", "Serverless"],
            "Powered by AI",
            ["Native apps: modernize or consolidate fragmented Android and iOS codebases", "Cross-platform: migrate monoliths, desktop apps, and legacy systems onto modern, cloud-native platforms", "Backend & serverless: specialized in Rust for performance-critical services and C/C++ rewrites", "Security: close the gaps legacy systems accumulate", "Zero downtime: phased migrations with rollback safety and QA validation", "AI-native from day one"]),
        new("sw-data", "software-ai", "Data Engineering & Migration with AI", "Service",
            "Creation and migration of data with applied AI — pipelines, databases, and APIs built and handed off as yours to keep.",
            "Automated Python and AI pipelines that source, structure, clean, migrate, and continuously audit data from any system — including running directly against a client's own web pages when no API exists. We work across Postgres, MySQL, MongoDB and Firestore — designing schemas, provisioning the cloud infrastructure to host them, and building the REST or GraphQL APIs that expose that data to your other tools. We don't claim ownership of any data we migrate or create — you get the finished pipeline, database, and documentation as a deliverable you fully own.",
            ["Python", "Rust", "Claude Code", "Supabase MCP", "Firebase", "Vertex AI"],
            "Powered by AI",
            ["Data Engineering", "Migration", "APIs"]),

        // ───────────── Software · Agentic AI Quick Sessions ─────────────
        new("session-coding", "software-sessions", "Agentic Coding", "Quick session",
            "Web (Next.js/TypeScript), Android, iOS & Kotlin Multiplatform in one session.",
            "Rapid-start sessions for people who want to build a project or product, using AI-accelerated development. Web (Next.js/TypeScript), Android, iOS & Kotlin Multiplatform in one session, backed by Firebase (Firestore, FCM, Auth) or Supabase (Postgres, pgvector, Edge Functions).",
            ["Code", "Next.js", "Kotlin Multiplatform", "Firebase", "Supabase"], "",
            ["Private: 1:1 Sprint — idea to deployed product in 4 hours", "Group: up to 8 participants — ideal for team sprints", "Confidential and NDA-protected", "Session summary plus your deliverable within 24 hours"]),
        new("session-ui", "software-sessions", "Agentic UI Design", "Quick session",
            "Figma AI (Figma Make) and Stitch: prototypes, design systems and high-fidelity UI.",
            "Figma AI (Figma Make): prototypes & design systems inside your Figma workspace. Stitch: prompt or image reference → high-fidelity UI design + frontend code.",
            ["Design", "Figma AI", "Stitch"], "",
            ["Private: 1:1 Sprint — idea to deployed product in 4 hours", "Group: up to 8 participants — ideal for team sprints", "Confidential and NDA-protected"]),
        new("session-product", "software-sessions", "Agentic Product Design", "Quick session",
            "Firebase vs. Supabase; Google AI Studio vs. Vertex AI — the strategy calls, made together.",
            "Firebase vs. Supabase: real-time + mobile push vs. Postgres + pgvector + Claude MCP. Google AI Studio vs. Vertex AI: fast Gemini prototyping vs. production-grade inference.",
            ["Strategy", "Firebase", "Supabase", "Google AI Studio", "Vertex AI"], "",
            ["Private: 1:1 Sprint — idea to deployed product in 4 hours", "Group: up to 8 participants — ideal for team sprints", "Confidential and NDA-protected"]),

        // ───────────── Software · Open-Source Showcase ─────────────
        new("oss-leyreal-api", "software-opensource", "leyreal-api", "Open source",
            "Public architecture showcase of LeyReal's paid Rust API.",
            "Public architecture showcase of LeyReal's paid Rust API — Vercel and Neon Postgres, the same endpoint shapes and per-key opaque-ID scheme as the private implementation, with no database and no real corpus data.",
            ["Rust", "REST API", "Open Source", "MIT"], "MIT",
            Url: "https://github.com/Artificialss/leyreal-api"),
        new("oss-cmm", "software-opensource", "showcase-cmm", "Open source",
            "Compose Multiplatform showcase app for Android & iOS.",
            "Open-source Compose Multiplatform showcase app for Android & iOS — MVP architecture, custom Canvas charts. See our code quality first-hand.",
            ["Kotlin", "Compose Multiplatform", "MVP", "Open Source"], "MIT",
            Url: "https://github.com/Artificialss/showcase-cmm"),
        new("oss-nextjs", "software-opensource", "showcase-nextjs", "Open source",
            "Next.js landing page adapted from our real design system.",
            "Open-source Next.js landing page adapted from our real design system — TypeScript, Tailwind, no backend.",
            ["Next.js", "TypeScript", "Tailwind", "Open Source"], "MIT",
            Url: "https://github.com/Artificialss/showcase-nextjs"),
        new("oss-android", "software-opensource", "showcase-android", "Open source",
            "Native Android app — Kotlin, Jetpack Compose, MVVM, Clean Architecture, Koin DI.",
            "Open-source native Android app — Kotlin, Jetpack Compose, MVVM, Clean Architecture, Koin DI.",
            ["Kotlin", "Jetpack Compose", "MVVM", "Open Source"], "MIT",
            Url: "https://github.com/Artificialss/showcase-android"),
        new("oss-ios", "software-opensource", "showcase-ios", "Open source",
            "Native iOS app — Swift, SwiftUI, MVVM, Clean Architecture, the modern @Observable pattern.",
            "Open-source native iOS app — Swift, SwiftUI, MVVM, Clean Architecture, the modern @Observable pattern.",
            ["Swift", "SwiftUI", "MVVM", "Open Source"], "MIT",
            Url: "https://github.com/Artificialss/showcase-ios"),
        new("oss-flutter", "software-opensource", "showcase-flutter", "Open source",
            "Cross-platform app for Android and iOS — Flutter, Dart, Clean Architecture, BLoC/Cubit.",
            "Open-source cross-platform app for Android and iOS — Flutter, Dart, Clean Architecture, BLoC/Cubit, GetIt + injectable, Freezed and fpdart.",
            ["Flutter", "Dart", "BLoC", "Open Source"], "MIT",
            Url: "https://github.com/Artificialss/showcase-flutter"),

        // ───────────── Software · Engagement Models ─────────────
        new("engage-us", "software-engagement", "United States Outsourcing", "Engagement model",
            "Hire our group of experts and AI agents under a straightforward 1099 contractor agreement.",
            "This model allows you to hire our group of experts and AI agents under a straightforward 1099 contractor agreement. The team is led by a U.S. citizen, ensuring no W-8BEN forms, no payroll withholding friction, and zero agency markup. Final rates are tailored per project scope and engagement length.",
            ["1099-NEC", "Outsourcing"], "Priority",
            ["35–50% savings vs. California & Delaware senior engineer salaries", "Direct 1099 contractor relationship — clean tax documentation", "U.S.-led operations eliminate international compliance overhead", "Senior-level output powered by agentic AI workflows"]),
        new("engage-cr", "software-engagement", "Costa Rica — SMBs & Government", "Engagement model",
            "A predictable flat-rate model for national business growth, also available through SICOP.",
            "We support national business growth with a predictable flat-rate model. Full-stack project development with no surprise invoices — capped monthly cost so you can plan ahead. Also available for public sector projects through SICOP. Final rates are tailored per project scope and engagement length.",
            ["SICOP", "Flat rate", "Hacienda"], "Flat Rate",
            ["Flat monthly rate — predictable, no hidden fees", "Full-stack development: web, mobile, AI integration", "Same senior team and AI-driven workflow", "Registered SICOP vendor for public procurement", "Compliant with Hacienda contracting standards"]),

        // ───────────── Software · R&D ─────────────
        new("rnd-korge", "software-rnd", "Multiplatform Game — KorGE + Compose Multiplatform", "R&D",
            "A production-grade game on KorGE with Compose Multiplatform UI overlays and menus.",
            "Building a production-grade game on KorGE — the Kotlin-native multiplatform game engine — with KorGE-Compose bridging in Compose Multiplatform for UI overlays and menus. One Kotlin codebase ships to Android, iOS, desktop, and web, with shared game logic, real-time backend, and a live in-game economy. The reactive data layer connects game events to backend services in real time via Supabase Realtime.",
            ["Kotlin", "Compose Multiplatform", "2D / 3D", "Real-Time Data", "Game Dev", "MVVM"], "In progress"),
        new("rnd-hbar", "software-rnd", "HBAR-GT — Hedera Game Treasury", "R&D",
            "Unified payment and digital asset infrastructure for games on the Hedera network.",
            "Building a unified payment and digital asset infrastructure for games on the Hedera network — a single SDK that lets studios manage in-game economies, asset ownership, and payments across crypto and traditional rails: a treasury vault, a client paywall SDK that handles purchases through Stripe, PayPal, and HBAR, and a company dashboard for currency management, billing, webhooks, and custom security rules.",
            ["Hedera", "$HBAR", "Stripe", "PayPal", "Game Economy", "Digital Assets", "Payments SDK"], "In progress"),

        // ───────────── Legal · Advisory calls ─────────────
        new("legal-quick", "legal-calls", "Quick Consultation", "Advisory call",
            "A focused call to get fast clarity on a specific legal question.",
            "Get answers to any question about the Costa Rican legal system on a one-on-one call. We provide advisory only and connect you with real, licensed Costa Rican lawyers who adjust to your needs.",
            ["30 minutes", "English", "Spanish"], "",
            ["Any Costa Rica legal topic", "English or Spanish", "Connected with a licensed Costa Rican lawyer"],
            Price: "$20 / 30 minutes"),
        new("legal-hour", "legal-calls", "Full Advisory Hour", "Advisory call",
            "In-depth guidance when your situation needs more time and detail.",
            "Get answers to any question about the Costa Rican legal system on a one-on-one call. We provide advisory only and connect you with real, licensed Costa Rican lawyers who adjust to your needs.",
            ["1 hour", "English", "Spanish"], "Most popular",
            ["Any Costa Rica legal topic", "English or Spanish", "Connected with a licensed Costa Rican lawyer"],
            Price: "$40 / 1 hour"),
        new("legal-info", "legal-calls", "Legal Info Request", "Email reply",
            "Send us your question and get a written response from our legal team — no call required.",
            "Send us your question and get a written response from our legal team — no call required. Advisory service only: Artificialss does not provide binding legal representation — we connect you with independent, licensed Costa Rican attorneys suited to your case.",
            ["Email", "English", "Spanish"], "",
            Price: "Free"),

        // ───────────── Legal · Leyreal.com features ─────────────
        new("leyreal-lookup", "legal-leyreal", "Check Costa Rican legal information", "Feature",
            "Search laws, procedures, and requirements, explained in plain language.",
            "Search laws, procedures, and requirements, explained in plain language. For guidance only — not a substitute for a licensed attorney.",
            ["AI", "Plain language"], "Live Beta"),
        new("leyreal-scan", "legal-leyreal", "Scan your documents", "Feature",
            "Upload a contract or legal paper and AI flags whether the legal aspects are correct.",
            "Upload a contract or legal document and AI reviews every clause against Costa Rican law, flagging risks and abusive terms.",
            ["OCR", "AI", "PDF.js"], "Live Beta"),
        new("leyreal-chat", "legal-leyreal", "AI legal chat", "Feature",
            "Ask questions about Costa Rican legislation or your specific situation.",
            "Ask questions about Costa Rican legislation or your specific situation in plain language and get AI-guided answers.",
            ["AI"], "Live Beta"),
        new("leyreal-database", "legal-leyreal", "Free public law database & dictionary", "Feature",
            "An open, continuously updated registry of Costa Rican legislation, decrees, and jurisprudence.",
            "An open, continuously updated registry of Costa Rican legislation, decrees, and jurisprudence — searchable and free for anyone.",
            ["Open data"], "Live Beta"),
        new("leyreal-multicountry", "legal-leyreal", "Multi-country by design", "Feature",
            "Starting with Costa Rica, built so more countries' legal systems can be added.",
            "Starting with Costa Rica, built so more countries' legal systems can be added under the same app and API.",
            ["Roadmap"], "Live Beta"),

        // ───────────── Legal · How We Can Help ─────────────
        new("help-immigration", "legal-help", "Immigration & Residency", "Practice area",
            "Temporary and permanent residency, visas, citizenship and family reunification.",
            "An English-speaking advisor connects you with the licensed Costa Rican attorney best suited to your matter — residency, real estate, corporate formation, or family law.",
            ["Immigration", "DGME"], "",
            ["Temporary & Permanent Residency", "Work & Investor Visas", "Citizenship Applications", "Family Reunification", "Visa Renewals & Extensions"]),
        new("help-realestate", "legal-help", "Real Estate Legal Advisory", "Practice area",
            "Comprehensive legal advice on real estate transactions.",
            "Comprehensive legal advice on real estate transactions. We handle purchases, due diligence, lease agreements, and condominium regulations under Costa Rican law. Title searches, due diligence, closings, National Registry filings, and maritime zone (ZMT) advisory — for buyers, sellers, and institutional investors.",
            ["Real Estate", "National Registry", "ZMT"], "",
            ["Property Purchases & Sales", "Title Verification & Registry", "Condominium Law", "Zoning & Land Use Permits", "Foreign Ownership Compliance"]),
        new("help-corporate", "legal-help", "Corporate Setup", "Practice area",
            "Business incorporation, permits, tax support and governance.",
            "Corporate structuring for individuals, investors, and businesses operating in Costa Rica — with streamlined processes to reduce costs for SMBs, expats, and startups.",
            ["Corporate", "SA / SRL"], "",
            ["Business Incorporation (SA / SRL)", "Permits & Operating Licenses", "Tax & Accounting Support", "Corporate Governance", "Annual Compliance Filings"]),
        new("help-diligence", "legal-help", "Due Diligence & Verification", "Practice area",
            "Title and lien searches, investigations and investment risk assessment.",
            "Due diligence and verification for buyers and investors in Costa Rica, handled by experienced, bar-certified Costa Rican lawyers.",
            ["Due Diligence"], "",
            ["Title & Lien Searches", "Legal & Financial Investigations", "Investment Risk Assessment", "Environmental Compliance Checks", "Seller Background Verification"]),
        new("help-representation", "legal-help", "Legal Representation", "Practice area",
            "Contracts and notary services, dispute resolution, labor law and appeals.",
            "Employment contracts, terminations, CCSS obligations, and Ministerio de Trabajo filings — handled by attorneys specialized in Costa Rican labor law — plus contract, notary and dispute-resolution work through our network of licensed attorneys.",
            ["Labor Law", "Notary", "Mediation"], "",
            ["Contract & Notary Services", "Dispute Resolution & Mediation", "Criminal Defense", "Labor Law & Employment Disputes", "Administrative Appeals"]),
        new("help-escrow", "legal-help", "Escrow & Transaction Support", "Practice area",
            "Secure escrow, funds management and closing coordination.",
            "Escrow and transaction support for property and business deals in Costa Rica, with clear communication, no hidden fees, and full compliance.",
            ["Escrow", "Closing"], "",
            ["Secure Escrow Services", "Funds & Transaction Management", "Closing Coordination", "Cross-Border Payment Facilitation", "Regulatory Compliance Review"]),

        // ───────────── Legal · Residency Pathways ─────────────
        new("res-pensionado", "legal-residency", "Pensionado", "Residency category",
            "For retirees with a guaranteed pension income.",
            "For retirees with a guaranteed pension income. The most accessible category — ideal for expats on Social Security, military, or private pension. Minimum $1,000/month certified income from a government or institutional pension.",
            ["Retiree", "Temporary Residency", "Cat. 01"], "Retiree",
            ["Pension certificate from issuing institution", "Proof of $1,000/month minimum income", "Issued by government, company, or insurance entity", "Pension must be lifetime or permanent"]),
        new("res-rentista", "legal-residency", "Rentista", "Residency category",
            "For individuals with passive income from investments, property, or savings.",
            "For individuals with passive income from investments, property, or savings. Two approved paths: prove $2,500/month in passive income from a foreign source, or demonstrate a $60,000 bank deposit held for a minimum of 5 years.",
            ["Passive Income", "Temporary Residency", "Cat. 02"], "Rentier",
            ["$2,500/month passive income from foreign source, OR", "$60,000 certified bank deposit (5-year hold)", "Notarized letter from financial institution", "Proof income is passive — not employment income"]),
        new("res-investor", "legal-residency", "Inversionista (Investor)", "Residency category",
            "For those committing a minimum of $150,000 into Costa Rica.",
            "For those committing a minimum of $150,000 into Costa Rica — real estate, business formation, or government bonds. Includes significant tax benefits and a direct pathway to permanent residency and eventual citizenship.",
            ["Investor", "Temporary Residency", "Law 9996", "Cat. 03"], "Investor",
            ["Minimum $150,000 investment in CR", "Real estate deed, business reg., or bond certificate", "Investment must benefit Costa Rican economy", "Tax exemptions on import of personal goods + vehicle"]),
        new("res-family", "legal-residency", "Family Tie with a Costa Rican Citizen", "Residency category",
            "For immediate family members of Costa Rican citizens.",
            "For immediate family members of Costa Rican citizens — spouses, minor children, and siblings qualify. Grants access to the CAJA public health system, work permits, and other residency benefits without income requirements.",
            ["Family Tie", "Temporary / Permanent Residency", "Cat. 04"], "Family Tie",
            ["Spouse, child, or sibling of Costa Rican citizen", "Apostilled marriage or birth certificate", "CR citizen must register family relationship", "Access to CAJA, work permit, and full benefits"]),
        new("res-nomad", "legal-residency", "Digital Nomad", "Residency category",
            "Costa Rica's fast-track visa for remote workers and digital entrepreneurs.",
            "Costa Rica's fast-track visa for remote workers and digital entrepreneurs. Approved in under 30 days — the fastest residency route available. Income must come entirely from foreign sources, not Costa Rican employers.",
            ["Special Stay Category", "Law 10008", "Cat. 05"], "Digital Nomad",
            ["$3,000/month income from foreign employer or clients", "Remote work contract or freelance proof", "Valid international health insurance", "Approval typically under 30 days"]),
        new("res-worker", "legal-residency", "Company Staff / Employee", "Residency category",
            "For technical specialists and executives hired by Costa Rican companies.",
            "For technical specialists and executives hired by Costa Rican companies. Requires employer sponsorship and proof that the position requires specialized expertise not readily available in the local labor market.",
            ["Worker", "Temporary Residency", "Cat. 06"], "Worker",
            ["Employment contract with a CR-registered company", "Proof of specialized technical or executive role", "Company letter certifying the hire", "Skills not available locally (MTSS review)"]),

        // ───────────── Legal · Residency essentials (migration guide) ─────────────
        new("guide-general", "legal-guide", "General Requirements", "Guide",
            "Applies to all categories, managed by the DGME through the Trámite Ya digital platform.",
            "Everything you need to regularize your immigration status as a foreigner. These requirements apply to all categories. Our attorneys prepare every document package for you — apostilles included.",
            ["DGME", "Law 8764", "Law 9996", "Law 10008"], "2026–2027",
            ["Passport: valid, with a certified copy of all pages", "Registration form with original signature", "Criminal background check: apostilled + translated, valid 6 months", "Consular registration: mandatory since 2023", "Fingerprinting at the Ministry of Public Security (over 12)", "Apostille / legalization of all foreign documents", "Medical report", "Application fee: $50 USD through Banco de Costa Rica (BCR)"]),
        new("guide-fees", "legal-guide", "Costs & Fees 2026", "Guide",
            "Updated fees — Resolution DJUR-0596-11-2024-JM. All amounts in USD.",
            "All amounts in USD. Local currency fees converted at 500 CRC = $1 USD. Fees set by DGME under Laws 8764, 9996 & 10008. Subject to change.",
            ["DGME", "DIMEX"], "2026",
            ["Residency application fee: $50.00", "Category change (from tourist status): $200.00", "DIMEX card — official base cost: $43.00", "DIMEX card — actual counter cost: ~$128–$133", "Fiscal stamps (per file): $0.25 + ~$0.01/page", "Civil Registry certificate: $3.15", "Digital Nomad visa: $100.00", "Expired DIMEX penalty: $3.00 / month"]),
        new("guide-ccss", "legal-guide", "CCSS — Costa Rican Social Security", "Guide",
            "CCSS enrollment is a mandatory condition for any renewal.",
            "All temporary or permanent residents must enroll within 22 business days of residency approval. Staying current is non-negotiable to renew or change category. Example: a rentista with declared income of $2,500/month may pay approximately $400 USD/month in CCSS contributions. Digital nomads and religious volunteers are exempt if they hold an active international health insurance policy.",
            ["CCSS", "Social Security"], "",
            ["Health (SEM): 5.50%", "Pension (IVM): 4.33%", "Total estimated: ~10–13% of declared income"]),
        new("guide-deposit", "legal-guide", "Guarantee Deposit", "Guide",
            "A refundable deposit with the DGME to cover potential repatriation costs.",
            "Every foreigner granted residency must deposit with the DGME to cover potential repatriation costs. Amount varies by category and country of origin. The deposit is refundable upon voluntarily relinquishing residency, obtaining Costa Rican citizenship, or permanently leaving the country.",
            ["DGME"], "",
            ["$300 — general category (maximum)", "$100 — children of Costa Rican citizens", "$100 — Digital Nomad (stay category)", "$30 — agricultural workers (employer-paid)"]),
        new("guide-times", "legal-guide", "Estimated Processing Times", "Guide",
            "Plan ahead: from under 30 days to up to 24 months.",
            "While the application is in process, the foreigner may legally remain in the country and enter or exit as needed, provided they carry the open file receipt issued by the DGME.",
            ["DGME"], "",
            ["Pensionado / Rentista: 10–14 months", "Complex Rentista cases: up to 24 months", "Investor: 12+ months", "Digital Nomad: < 30 days", "DIMEX renewal: 10–22 business days"]),
        new("guide-permanent", "legal-guide", "Permanent Residency — Unrestricted Status", "Guide",
            "The final step: by temporality, by family tie, or through a child born in Costa Rica.",
            "Unrestricted permanent residents can work in any paid activity without additional permits from the Ministry of Labor, with rights equivalent to a national citizen except political rights. Status does not expire — periodic renewal of the DIMEX identity card is required, and residents must visit Costa Rica at least once a year.",
            ["Permanent Residency", "DIMEX"], "",
            ["By temporality: 3 consecutive years of temporary residency", "By family tie: direct access for qualifying relatives", "Child born in CR: covers parents and minor siblings", "Category change fee: $200 USD if started as a tourist"]),
        new("guide-naturalization", "legal-guide", "Naturalization — Costa Rican Citizenship", "Guide",
            "Costa Rica recognizes dual nationality.",
            "Costa Rica recognizes dual nationality. The required residency period varies by the applicant's nationality: 5 years for Central Americans, Ibero-Americans, and Spaniards by birth; 7 years for all other nationalities.",
            ["Citizenship", "La Gaceta"], "",
            ["Spanish language proficiency exam", "Social studies exam: Costa Rican history and values", "Proof of financial solvency", "Good conduct certified by witnesses", "Updated criminal records from all countries of residence", "Official notice published in La Gaceta"]),

        // ───────────── Academy · Educators & Students ─────────────
        new("course-educators", "academy-educators", "AI for Educators", "Workshop",
            "Save hours every week with AI tools built for teaching.",
            "A practical introduction to AI tools that reduce planning time, improve content quality, and help educators set clear boundaries around student AI use. Audience: teachers & education professionals.",
            ["2 hours", "Workshop", "ES / EN"], "Beginner",
            ["AI tools overview for education", "Prompt writing for lesson design", "Academic integrity & AI policies", "Responsible, privacy-safe use"]),
        new("course-students", "academy-educators", "AI for Students", "Workshop",
            "Use AI to learn better — not to skip the learning.",
            "Practical AI skills for research, writing, and studying — paired with critical thinking habits that keep students in control of their education. Audience: secondary & university students.",
            ["2 hours", "Workshop", "ES / EN"], "Beginner",
            ["AI-assisted research & source checking", "Spotting hallucinations and bad info", "Writing with AI without losing your voice", "Academic integrity in the AI era"]),
        new("course-education", "academy-educators", "AI in Education", "Workshop",
            "Build a personal AI workspace that works while you don't.",
            "Move from occasional AI use to a fully configured professional workflow. Custom AI projects, automated document pipelines, and deep research tools. Audience: educators with prior AI experience.",
            ["2 hours", "Workshop", "ES / EN"], "Intermediate",
            ["Persistent AI project configuration", "Custom document & content factories", "Deep research for lesson planning", "Intro to workflow automation"]),

        // ───────────── Academy · Context, Coding & Workflow ─────────────
        new("course-context", "academy-technical", "Context Engineering", "Workshop",
            "Stop talking to AI. Start engineering it.",
            "Learn how context shapes AI behavior, write effective system prompts, connect external tools, and build AI configurations that work every time. Audience: professionals, power users & team leads.",
            ["2 hours", "Workshop", "ES / EN", "MCP"], "Intermediate",
            ["System prompt design", "Model Context Protocol (MCP) live", "Skills & subagent introduction", "Build a real AI configuration"]),
        new("course-agentic-coding", "academy-technical", "Agentic Coding", "Workshop",
            "Ship real software by directing AI — not writing every line.",
            "Build and deploy real products using Claude Code, Antigravity, Figma AI, and Supabase — with Vertex AI powering production inference. From idea to a running app in a single workshop session. Audience: developers & technical professionals.",
            ["2 hours", "Workshop", "ES / EN", "Claude Code", "Antigravity"], "Intermediate–Advanced",
            ["Claude Code & Antigravity in production", "Design-to-code with Figma AI", "Vertex AI for production inference", "Full deploy to Vercel or Supabase"]),
        new("course-workflow", "academy-technical", "Agentic Workflow Design", "Intensive program",
            "Build AI systems that work for you — even when you're not there.",
            "A hands-on 4-week intensive: design, build, and present a working agentic system. Skills, subagents, MCP integrations, and a live showcase. Our flagship intensive covers multi-agent orchestration, observability, governance, security boundaries, and real enterprise case studies. Max 50 participants.",
            ["4 weeks", "8 sessions", "~16 hours", "ES / EN", "MCP"], "Advanced",
            ["Context engineering mastery", "Custom skills & subagent design", "Background tasks & remote control", "Live showcase of your own system"]),
        new("course-custom", "academy-technical", "Custom training for your organization", "Program",
            "Tailored programs for your industry, team size, and goals.",
            "We design tailored programs for your industry, team size, and goals. In-person, online, or hybrid. Groups of 10 or more receive a discount and priority scheduling.",
            ["In-person", "Online", "Hybrid"], ""),

        // ───────────── Academy · Inclusive Language ─────────────
        new("course-inclusive", "academy-inclusive", "Inclusive Language — Academic & Formal", "Workshop",
            "Based on the UCR Guide by Montserrat Casasola Romero.",
            "A practical workshop grounded in the 'Guía de Lenguaje Inclusivo de Género y Neutro' published by the Universidad de Costa Rica (CIEM, 2025). Taught by Montserrat Casasola Romero — co-author of the guide, linguist, and gender specialist. Learn communicative strategies that make all identities visible in formal and academic writing, without sacrificing clarity or grammatical quality.",
            ["2 hours", "Workshop", "ES", "UCR · CIEM 2025"], "All Levels",
            ["Lexical strategies: epicene nouns, collective forms, abstract titles", "Syntactic strategies: impersonal 'se', passive reformulations", "Non-binary language: the -e morpheme, @, x — when and how", "Hands-on rewriting exercises with real academic texts"]),
    ];

    // Small artificial latency so loading states are visible in the demo.
    static async Task<T> Delay<T>(T value) { await Task.Delay(150); return value; }

    public Task<MenuSection> GetSectionAsync(string sectionKey) => Delay(_sections[sectionKey]);

    public Task<Category?> GetCategoryAsync(string categoryId) => Delay(_categories.GetValueOrDefault(categoryId));

    public Task<IReadOnlyList<Offering>> GetOfferingsAsync(string categoryId) =>
        Delay<IReadOnlyList<Offering>>(_categoryItems.TryGetValue(categoryId, out var ids)
            ? ids.Select(id => _offerings[id]).ToList()
            : []);

    public Task<Offering?> GetOfferingAsync(string offeringId) => Delay(_offerings.GetValueOrDefault(offeringId));

    public Task<IReadOnlyList<Offering>> SearchAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return Delay<IReadOnlyList<Offering>>([]);
        var q = query.Trim();
        bool Has(string? s) => s?.Contains(q, StringComparison.OrdinalIgnoreCase) == true;
        return Delay<IReadOnlyList<Offering>>(_offerings.Values
            .Where(o => Has(o.Name) || Has(o.Kind) || Has(o.Status) || Has(o.Summary) || Has(o.Description)
                     || o.Tags.Any(Has) || Has(_categories[o.CategoryId].Title))
            // Name matches first, then tag matches, then everything else.
            .OrderBy(o => Has(o.Name) ? 0 : o.Tags.Any(Has) ? 1 : 2)
            .Take(50).ToList());
    }

    public Task<IReadOnlyList<Pillar>> GetLabPillarsAsync() => Delay<IReadOnlyList<Pillar>>(
    [
        new("Social Impact First", "Our entire product portfolio is built with environmental responsibility and social impact in mind — every release is designed to help the people, communities, and ecosystems it serves.", "🌱"),
        new("Ecological Footprint", "Model selection, caching, and infrastructure decisions are made with energy cost as a first-class input. We prefer Costa Rican hydro-grid hosting and report compute consumption transparently.", "💧"),
        new("Transparent Agents", "In every public-facing agent — legal review, ecological audit, education — we publish the actions taken, the model used, and the human review applied. No opaque automation reaches end users.", "🔍"),
        new("Open AI Curriculum", "Our Academy publishes a complete ethical-AI education path — from introductory workshops to advanced programs on edge AI and agentic systems — kept free or open-source for educators, students, and community projects.", "📖"),
    ]);

    public Task<IReadOnlyList<Offering>> GetFeaturedPortfolioAsync() => Delay<IReadOnlyList<Offering>>(
        new[] { "lettras-org", "papasar", "antiquantum", "cryptoally-dev", "leyreal-com", "leyreal-api", "marca-eco", "data-sourcing", "ling-manuals" }
            .Select(id => _offerings[id]).ToList());

    public Task<IReadOnlyList<PromoTile>> GetExploreTilesAsync() => Delay<IReadOnlyList<PromoTile>>(
    [
        new("Software Solutions", "AI-powered software development, designed to be handed off.", "See Software Solutions", "⚡", Green, "software-ai"),
        new("Open Source Showcase", "See our engineering quality, in public.", "View the repos", "🧩", Orange, "software-opensource"),
        new("Legal Advisory", "Costa Rican legal advisory and licensed-attorney connections.", "Open the Legal section", "⚖️", Plum, "legal-help"),
        new("Migration and residency manuals", "Guides to the Pensionado, Rentista, Inversionista, Nómada Digital, Vínculo Familiar, and Trabajador categories.", "Read the migration guide", "🛂", Mint, "legal-residency"),
        new("Academy", "Three learning tracks for working with AI deliberately.", "See the Academy", "🎓", Brown, "academy-technical"),
    ]);

    public Task<IReadOnlyList<Pillar>> GetWhoWeAreAsync() => Delay<IReadOnlyList<Pillar>>(
    [
        new("Edge Tech for Under-Served Regions", "We deploy frontier AI, post-quantum security, and field-grade hardware in zones that rarely see this kind of infrastructure — proving the cutting edge does not have to live in a metropolitan office.", "📡"),
        new("Information Access as a Right", "Open knowledge, open AI tooling, and translated learning materials. We work to remove the language, geography, and cost barriers that keep advanced information out of most hands.", "🌐"),
        new("Ethical Labs Built for People", "Every product and curriculum is designed first for the people who use it — students, educators, conservationists, small operators — not only for enterprise clients.", "🤲"),
        new("Local Businesses, National Reach", "We help local businesses adopt AI, modernize their software, and navigate legal and compliance work — starting with companies in our zone and extending across Costa Rica.", "🇨🇷"),
    ]);
}
