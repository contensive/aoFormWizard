## Contensive Patterns Reference

This project is built on the Contensive platform. Before implementing any Contensive-specific code (admin UI, addons, database models, collection XML, portals, page widgets, remote methods, etc.), you MUST read the relevant pattern documentation.

**Start here — read the patterns index to find the right pattern for your task:**
- [Contensive Patterns Index](https://raw.githubusercontent.com/contensive/Contensive5/refs/heads/main/patterns/index.md)

Then read the specific pattern(s) that apply to the work you are doing. Key patterns include:
- [AdminUI Pattern](https://raw.githubusercontent.com/contensive/Contensive5/refs/heads/main/patterns/adminui-pattern.md) — LayoutBuilderList, LayoutBuilderNameValue, filters, sorting, pagination, CSV export
- [Addon Collection Pattern](https://raw.githubusercontent.com/contensive/Contensive5/refs/heads/main/patterns/addon-collection-pattern.md) — collection XML, CDefs, Fields, packaging
- [Database Models Pattern](https://raw.githubusercontent.com/contensive/Contensive5/refs/heads/main/patterns/database-models-pattern.md) — typed C# model classes
- [Addon Pattern](https://raw.githubusercontent.com/contensive/Contensive5/refs/heads/main/patterns/addon-pattern.md) — addon architecture and types
- [Portal Pattern](https://raw.githubusercontent.com/contensive/Contensive5/refs/heads/main/patterns/portal-pattern.md) — portal-style admin interfaces
- [Page Widget Pattern](https://raw.githubusercontent.com/contensive/Contensive5/refs/heads/main/patterns/addon-page-widget-pattern.md) — design block widgets
- [Best Practices](https://raw.githubusercontent.com/contensive/Contensive5/refs/heads/main/patterns/best-practices-pattern.md) — error handling, try/catch, coding conventions
- [Security Best Practices](https://raw.githubusercontent.com/contensive/Contensive5/refs/heads/main/patterns/security-best-practices.md) — authentication, authorization, secure coding

Do NOT implement Contensive features from memory — always fetch and read the current pattern documentation first.

## GUIDs

When a GUID is needed (collection XML, addon definitions, CDefs, etc.), always generate a real unique GUID using the command line rather than hand-typing one:

```bash
python3 -c "import uuid; print(f'{{{uuid.uuid4()}}}'.upper())"
```

Never use patterned or sequential GUIDs like `{A1B2C3D4-...}` — they risk collisions.

## Portal Context IDs (formId, formPageId, etc.)

Portal addon features pass context IDs (like `formId`, `formPageId`, `formQuestionId`) between views. Three mechanisms are involved, and they must be used correctly together to avoid duplication or broken navigation.

### How context IDs flow

1. **`cp.Doc.AddRefreshQueryString(key, value)`** — Adds the key/value to the form action URL querystring. The portal framework also reads these values when building subnav links (`GetPortalFeatureLink` uses `refreshQueryString` internally). This is the primary mechanism for carrying context IDs forward.

2. **`layoutBuilder.addFormHidden(key, value)`** — Creates an `<input type="hidden">` in the form body. Only serialized by jQuery for AJAX callbacks (search, sort, pagination). Do NOT use this for context IDs that are already on the querystring via `AddRefreshQueryString` — doing so causes duplication.

3. **`cp.AdminUI.RedirectToPortalFeature(portalGuid, featureGuid, linkAppend)`** — Builds a redirect URL as: `GetPortalFeatureLink(...) + linkAppend + getOriginalQueryString()`. The `getOriginalQueryString()` method re-appends all original request querystring values (excluding only portal infrastructure keys like `addonguid`, `setportalguid`, `dstfeatureguid`).

### The duplication trap

If a context ID like `formId` is on the current request's querystring (because the previous view set it via `AddRefreshQueryString`) AND a redirect method passes it again in `linkAppend`, `getOriginalQueryString()` will duplicate it — producing `formId=1,1`. When the platform parses `"1,1"` as an integer it returns `0`, which breaks navigation.

### Correct pattern

**In addon `getView` methods:**
- Use `AddRefreshQueryString` for all context IDs (formId, formPageId, etc.)
- Do NOT use `addFormHidden` for the same context IDs
- `addFormHidden` is only for non-context values like `rowCnt`

**In `RedirectController`:**
- Before including a key/value in `linkAppend`, check if it already exists on the original request querystring with the same value. If it does, omit it from `linkAppend` to avoid duplication by `getOriginalQueryString()`.
- This project uses the `buildLinkAppend(cp, key, value)` helper for this check.

```csharp
// Only appends &key=value if the value isn't already on the original querystring
private static string buildLinkAppend(CPBaseClass cp, string key, int value) {
    var qs = cp.Request.QueryStringDictionary;
    if (qs != null && qs.TryGetValue(key, out string existingValue)) {
        if (existingValue == value.ToString()) {
            return "";
        }
    }
    return $"&{key}={value}";
}
```

## CPBaseClass API Reference

The full CPBaseClass API (every method, property, and overload) is published as DocFX-generated reference documentation:
- [CPBaseClass API](https://contensive.github.io/Contensive5/api/Contensive.BaseClasses.CPBaseClass.html)
- [All Base Classes](https://contensive.github.io/Contensive5/api/Contensive.BaseClasses.html)
- [Base Models](https://contensive.github.io/Contensive5/api/Contensive.BaseModels.html)

When you need to understand what methods are available on `cp.Db`, `cp.Content`, `cp.Email`, `cp.SMS`, `cp.AdminUI`, or any other CP subsystem, fetch the relevant API page above rather than guessing from patterns alone.
