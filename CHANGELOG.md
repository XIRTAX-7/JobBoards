# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-06-05

### Added

- `JobBoards.Abstractions` — `IJobBoardClient`, `Vacancy`, `VacancySearchParams`, `VacancySearchResult`, exceptions
- `JobBoards.HhRu` — hh.ru public API client with DI registration
- `JobBoards.ZarplataRu` — Zarplata.ru API client with optional API key
- URL parsing for vacancy page links (`ParseIdFromUrl`, `GetByUrlAsync`)
- Unit tests: mappers, URL parsing, search params
- Sample projects: `ConsoleQuickStart`, `AspNetCoreExample`
- CI workflow: build, test, pack
- Documentation in `docs/`

[1.0.0]: https://github.com/XIRTAX-7/JobBoards/releases/tag/v1.0.0
