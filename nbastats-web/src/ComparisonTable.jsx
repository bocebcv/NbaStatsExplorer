// Key of a player in a season, the same format the API uses ("playerId-season").
const keyOf = (p) => `${p.id}-${p.season}`;
const seasonLabel = (s) => `${s}-${String(s + 1).slice(2)}`;

// Shows the result of /api/compare: one row per category, one column per player and season.
function ComparisonTable({ comparison }) {
  const { players, categories, wins } = comparison;

  return (
    <div>
      <h2>Comparison</h2>

      <table>
        <thead>
          <tr>
            <th>Category</th>
            {players.map((p) => (
              <th key={keyOf(p)}>
                {p.firstName} {p.lastName} ({seasonLabel(p.season)})
              </th>
            ))}
          </tr>
        </thead>
        <tbody>
          {categories.map((category) => (
            <tr key={category.category}>
              <td>{category.category}</td>
              {category.values.map((v) => {
                // Only a single leader is highlighted; a tie has no winner.
                const isLeader =
                  category.leaderKeys.length === 1 && category.leaderKeys[0] === v.entryKey;

                return (
                  <td key={v.entryKey} style={{ fontWeight: isLeader ? "bold" : "normal" }}>
                    {v.value}
                  </td>
                );
              })}
            </tr>
          ))}
          <tr>
            <td>Categories won</td>
            {wins.map((w) => (
              <td key={w.entryKey}>{w.categoriesWon}</td>
            ))}
          </tr>
        </tbody>
      </table>
    </div>
  );
}

export default ComparisonTable;