// Shows the result of /api/compare: one row per category, one column per player.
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
              <th key={p.id}>
                {p.firstName} {p.lastName}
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
                  category.leaderIds.length === 1 &&
                  category.leaderIds[0] === v.playerId;

                return (
                  <td
                    key={v.playerId}
                    style={{ fontWeight: isLeader ? "bold" : "normal" }}
                  >
                    {v.value}
                  </td>
                );
              })}
            </tr>
          ))}
          <tr>
            <td>Categories won</td>
            {wins.map((w) => (
              <td key={w.playerId}>{w.categoriesWon}</td>
            ))}
          </tr>
        </tbody>
      </table>
    </div>
  );
}

export default ComparisonTable;