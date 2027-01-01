# FeedFilter Changelog

## 1.2.3

* Ignore ASCII control characters in XML documents

## 1.2.2

* Allow passing token to admin UI via `?token=` query parameter

## 1.2.1.1

* Upgrade dependencies

## 1.2.1

* Improve resiliency to bad XML - trim leading whitespace from retrieved feeds

## 1.2.0

* Upgrade to .NET 10

## 1.1.2

* Add `/_healthcheck` endpoint

## 1.1.1

* Support for filtering by categories specified with `<atom:category term="" />` tags (as prescribed by the Atom specification)

## 1.1.0

* Show tested values when testing feeds
* Redirect from `/` to `/_admin` in frontend (for Vite dev server)

## 1.0.3

* Fix copying links in admin UI (remove `_admin` from URL)

## 1.0.2

* Improve logging configuration

## 1.0.1

* Don't serve favicon if admin is disabled

## 1.0.0

Initial public release.
