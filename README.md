# Балът е на ход (BalatENaHod)

MVC „мини-игра“ за покана към класния. Всичко е на български.

## Какво НЕ е вътре
- Няма база данни
- Няма EF Core
- Няма миграции

## Как да го пуснеш (Visual Studio 2026, .NET 10)
1) Отвори `BalatENaHod.sln`
2) Run (IIS Express или Project)
3) Натисни **„Стартирай играта“** → оправи „бъга“ → мини 3 нива → отключи поканата.

## Къде се сменят снимките
`BalatENaHod/wwwroot/images`

## Важно
В проекта съм сложил „placeholder“ файлове за Bootstrap/jQuery, за да не липсват пътищата.
Ако искате истински Bootstrap:
- LibMan: `bootstrap` + `jquery` + `jquery-validation` + `jquery-validation-unobtrusive`
- или сменете линковете към CDN.
