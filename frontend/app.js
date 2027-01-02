const API_URL = "http://localhost:5112/api";

const statusElement = document.getElementById("status");
const clubsElement = document.getElementById("clubs");

async function loadClubs() {
  try {
    const response = await fetch(`${API_URL}/clubs`);

    if (!response.ok) {
      throw new Error(`The server answered with status ${response.status}`);
    }

    const clubs = await response.json();

    statusElement.textContent = clubs.length === 0 ? "No clubs yet." : "";
    clubs.forEach(showClub);
  } catch (error) {
    statusElement.textContent = "Could not load clubs. Is the API running?";
    console.error(error);
  }
}

function showClub(club) {
  const section = document.createElement("section");
  section.className = "club";

  const title = document.createElement("h2");
  title.textContent = club.name;

  const description = document.createElement("p");
  description.textContent = club.description;

  const button = document.createElement("button");
  button.textContent = "Show events";

  const eventsList = document.createElement("ul");
  eventsList.className = "events";

  button.addEventListener("click", () => loadEvents(club.id, eventsList));

  section.append(title, description, button, eventsList);
  clubsElement.append(section);
}

async function loadEvents(clubId, listElement) {
  listElement.textContent = "Loading...";

  try {
    const response = await fetch(`${API_URL}/clubs/${clubId}/events`);

    if (!response.ok) {
      throw new Error(`The server answered with status ${response.status}`);
    }

    const events = await response.json();

    listElement.textContent = "";

    if (events.length === 0) {
      const item = document.createElement("li");
      item.textContent = "No events yet.";
      listElement.append(item);
      return;
    }

    events.forEach((ev) => {
      const item = document.createElement("li");
      const when = new Date(ev.eventDate).toLocaleString();
      item.textContent = `${ev.title}: ${when}, ${ev.venue} (${ev.registeredCount}/${ev.capacity} seats taken)`;
      listElement.append(item);
    });
  } catch (error) {
    listElement.textContent = "Could not load events.";
    console.error(error);
  }
}

loadClubs();