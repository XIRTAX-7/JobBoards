# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.1] - 2026-12-31

### Fixed

- Both providers now use `JobBoards/1.0` as the default User-Agent. Set your application's name and contact address before calling the API.
- ConsoleQuickStart uses the selected provider's URL when demonstrating offline parsing after an API failure.

### Changed

- Added installation and configuration examples for both providers in Russian and English.
- Pinned builds to the .NET 10 SDK family. CI now uploads NuGet packages and their symbols.

## 1.0.0 - 2026-06-05

### Added

- `JobBoards.Abstractions` — `IJobBoardClient`, `Vacancy`, `VacancySearchParams`, `VacancySearchResult`, exceptions
- `JobBoards.HhRu` — hh.ru public API client with DI registration
- `JobBoards.ZarplataRu` — Zarplata.ru API client with optional API key
- URL parsing for vacancy page links (`ParseIdFromUrl`, `GetByUrlAsync`)
- Unit tests: mappers, URL parsing, search params
- Sample projects: `ConsoleQuickStart`, `AspNetCoreExample`
- CI workflow: build, test, pack
- Documentation in `docs/`

[1.0.1]: https://github.com/XIRTAX-7/JobBoards/releases/tag/v1.0.1
