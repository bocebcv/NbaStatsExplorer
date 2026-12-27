namespace NbaStats.Application.Models;

// One participant of a comparison: a player in a given season.
public record ComparisonEntry(int PlayerId, int Season);