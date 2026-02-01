document.getElementById("loadBtn").addEventListener("click", () => {
    fetch("https://jsonplaceholder.typicode.com/comments")
        .then(res => res.json())
        .then(data => {
            const tbody = document.querySelector("#dataTable tbody");
            tbody.innerHTML = ""; 

            data.forEach(item => {
                const tr = document.createElement("tr");

                tr.innerHTML = `
                    <td>${item.id}</td>
                    <td>${item.name}</td>
                    <td>${item.email}</td>
                    <td>${item.body}</td>
                `;

                tbody.appendChild(tr);
            });
        })
        .catch(err => console.error("Xəta baş verdi:", err));
});
    