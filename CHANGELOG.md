# Changelog

## [1.1.0](https://github.com/alexmg/Starrysky/compare/v1.0.7...v1.1.0) (2026-12-30)


### 🚀 Features

* store post history in JSONL format with migration ([#17](https://github.com/alexmg/Starrysky/issues/17)) ([c00158d](https://github.com/alexmg/Starrysky/commit/c00158d05b958230ddd7884478704445ce680ab9))
* weight newer stars higher when selecting a repository ([#15](https://github.com/alexmg/Starrysky/issues/15)) ([62fdd22](https://github.com/alexmg/Starrysky/commit/62fdd2270f10079a9b506a214e386b20a57d58fe))


### 🧪 Tests

* assert working directory in GitRepositoryFactoryTests ([#18](https://github.com/alexmg/Starrysky/issues/18)) ([76c889a](https://github.com/alexmg/Starrysky/commit/76c889a18ea1b86dbdf779704e4dcba57b05b26b))

## [1.0.7](https://github.com/alexmg/Starrysky/compare/v1.0.6...v1.0.7) (2026-12-11)


### 🐛 Bug Fixes

* handle missing repo description in PostBuilder ([#13](https://github.com/alexmg/Starrysky/issues/13)) ([b503f6c](https://github.com/alexmg/Starrysky/commit/b503f6c83740e7f569f366ed84b4a6a2aa875fd0))

## [1.0.6](https://github.com/alexmg/Starrysky/compare/v1.0.5...v1.0.6) (2026-11-02)


### 🌲 Dependencies

* Update NuGet packages ([82a63c0](https://github.com/alexmg/Starrysky/commit/82a63c076edff467aa05adde081f94814f835313))
* update NuGet packages and upgrade to net10.0 ([0725e6d](https://github.com/alexmg/Starrysky/commit/0725e6d922af9c1b16fe89fe21dff50dce2194ff))

## [1.0.5](https://github.com/alexmg/Starrysky/compare/v1.0.4...v1.0.5) (2025-04-26)


### 🌲 Dependencies

* Update NuGet packages ([47ab178](https://github.com/alexmg/Starrysky/commit/47ab178d366321409083fdfca068a03068d27637))
* Update NuGet packages ([efb5506](https://github.com/alexmg/Starrysky/commit/efb550615c427ffa683f26076c6594afba2966f8))
* Update xunit.v3 to 2.0.0 ([ff9d3ac](https://github.com/alexmg/Starrysky/commit/ff9d3ac4dd19d217b81f81bd7b99f39f667f9303))

## [1.0.4](https://github.com/alexmg/Starrysky/compare/v1.0.3...v1.0.4) (2025-02-06)


### 📖 Documentation Improvements

* Add packages used to credits in README ([5fa28f1](https://github.com/alexmg/Starrysky/commit/5fa28f1abb0f73cdbecef63158fbff572a7dcfb8))
* Default for dryRun input on push event ([a5453ea](https://github.com/alexmg/Starrysky/commit/a5453ead65b7704d4797fd833db4866c9ab1dfbd))

## [1.0.3](https://github.com/alexmg/Starrysky/compare/v1.0.2...v1.0.3) (2025-02-04)


### 🐛 Bug Fixes

* Use trusted domain for logo URL in README ([f1f9b9a](https://github.com/alexmg/Starrysky/commit/f1f9b9a184e731a313863a5a6c9b5a2d8dff0d95))

## [1.0.2](https://github.com/alexmg/Starrysky/compare/v1.0.1...v1.0.2) (2025-02-04)


### 🌲 Dependencies

* Update TestableIO.System.IO.Abstractions.Wrappers to 21.3.1 ([f1b7101](https://github.com/alexmg/Starrysky/commit/f1b71018b3526434f0bec29598b2514abde3aced))


### 📖 Documentation Improvements

* Additional badges in README ([81b3bb3](https://github.com/alexmg/Starrysky/commit/81b3bb32a6fcc29bc0f129d6d5e9c91872ca9aab))
* Improve wording in README instructions ([09658f2](https://github.com/alexmg/Starrysky/commit/09658f21b6e76b0bd188aa0d977e972a8b92d7e9))
* Include dry-run argument in README example workflow ([c3d7df9](https://github.com/alexmg/Starrysky/commit/c3d7df9afc350139b549cdc64658c1b2adebd561))
* Update block style for command in README ([e98e786](https://github.com/alexmg/Starrysky/commit/e98e786ed63036e869cd713b5aa4da285930118d))
* Update secret names in README ([f95428a](https://github.com/alexmg/Starrysky/commit/f95428ac585e8c80fd5ddd5e6497def2b64b8030))


### 🎨 Design Improvements

* Add language injections to JSON strings ([38fd013](https://github.com/alexmg/Starrysky/commit/38fd01311186a04350cd03b8f1d14b14d660c3fb))
* Remove unused using statement ([a219fcf](https://github.com/alexmg/Starrysky/commit/a219fcfb4514fedde7c3996ddf955f581b153935))

## [1.0.1](https://github.com/alexmg/Starrysky/compare/v1.0.0...v1.0.1) (2025-01-30)


### 🐛 Bug Fixes

* Ensure exit code from command is returned from entry point ([4c8975e](https://github.com/alexmg/Starrysky/commit/4c8975e58e2d0ece5dcb91fa8a0b8941e5bdc41b))
* Use github-actions[bot] for commit signature on GitHub Actions ([9631eb6](https://github.com/alexmg/Starrysky/commit/9631eb615851f9e353bca0d3b050520b91e57fc8))


### 📖 Documentation Improvements

* Add information on PAT to README ([d40343e](https://github.com/alexmg/Starrysky/commit/d40343e45598e79210a831d4beee327c0638206a))
* Add workflow_dispatch info to README ([1790c41](https://github.com/alexmg/Starrysky/commit/1790c415431c0ae9365cfddec735b3893d3c0cde))

## 1.0.0 (2025-01-29)


### 🚀 Features

* Initial commit of Starrysky ([140ac90](https://github.com/alexmg/Starrysky/commit/140ac90c0ecb1dd3c91698430a61308e60c98db4))


### 📖 Documentation Improvements

* Update README with details of automatic GitHub token ([16d7137](https://github.com/alexmg/Starrysky/commit/16d71373215537a6c83d98ca85ce58445b15efbd))

## [1.1.0](https://github.com/alexmg/Starrysky/compare/v1.0.0...v1.1.0) (2024-12-11)


### 🚀 Features

* Testing ([536add6](https://github.com/alexmg/Starrysky/commit/536add653e71ae38bb9c9d4b1c72f024d82cfa6a))

## 1.0.0 (2024-12-11)


### 🚀 Features

* Package publishing ([8a46a27](https://github.com/alexmg/Starrysky/commit/8a46a274464b9e6310ad2fdcad0564e8d50401a4))
