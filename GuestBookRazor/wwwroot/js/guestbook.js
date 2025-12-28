let currentUser = null;

async function loadUserInfo() {
    try {
        const response = await fetch('/?handler=UserInfo');
        currentUser = await response.json();
        updateUI();
    } catch (error) {
        console.error('Ошибка загрузки информации о пользователе:', error);
    }
}

function updateUI() {
    if (currentUser.isAuthenticated) {
        document.getElementById('addMessageForm').style.display = 'block';
        document.getElementById('guestInfo').style.display = 'none';
        document.getElementById('notAuthInfo').style.display = 'none';
    } else if (currentUser.isGuest) {
        document.getElementById('addMessageForm').style.display = 'none';
        document.getElementById('guestInfo').style.display = 'block';
        document.getElementById('notAuthInfo').style.display = 'none';
    } else {
        document.getElementById('addMessageForm').style.display = 'none';
        document.getElementById('guestInfo').style.display = 'none';
        document.getElementById('notAuthInfo').style.display = 'block';
    }
}

async function loadMessages() {
    try {
        const response = await fetch('/?handler=Messages');
        const messages = await response.json();
        displayMessages(messages);
    } catch (error) {
        console.error('Ошибка загрузки сообщений:', error);
        document.getElementById('messagesContainer').innerHTML = 
            '<div class="alert alert-danger">Ошибка загрузки сообщений</div>';
    }
}

function displayMessages(messages) {
    const container = document.getElementById('messagesContainer');
    
    if (messages.length === 0) {
        container.innerHTML = `
            <div class="alert alert-secondary text-center">
                <p class="mb-0">📭 Пока нет сообщений. Станьте первым, кто оставит запись в гостевой книге!</p>
            </div>
        `;
        return;
    }

    let html = '';
    messages.forEach(message => {
        const date = new Date(message.messageDate);
        const formattedDate = date.toLocaleString('ru-RU');
        
        html += `
            <div class="card mb-3 shadow-sm">
                <div class="card-body">
                    <table class="table table-borderless mb-0">
                        <tbody>
                            <tr>
                                <td class="fw-bold" style="width: 150px;">👤 Пользователь:</td>
                                <td class="text-primary">${escapeHtml(message.user.name)}</td>
                            </tr>
                            <tr>
                                <td class="fw-bold">📅 Дата и время:</td>
                                <td class="text-muted">${formattedDate}</td>
                            </tr>
                            <tr>
                                <td class="fw-bold align-top">💬 Сообщение:</td>
                                <td>${escapeHtml(message.messageText)}</td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </div>
        `;
    });

    container.innerHTML = html;
}

function escapeHtml(text) {
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

async function addMessage() {
    const messageText = document.getElementById('messageText').value.trim();
    const errorDiv = document.getElementById('messageError');
    
    if (!messageText) {
        errorDiv.textContent = 'Введите текст сообщения';
        errorDiv.style.display = 'block';
        return;
    }

    errorDiv.style.display = 'none';

    try {
        const response = await fetch('/?handler=AddMessage', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value || ''
            },
            body: JSON.stringify({ messageText: messageText })
        });

        const result = await response.json();

        if (result.success) {
            document.getElementById('messageText').value = '';
            await loadMessages();
        } else {
            errorDiv.textContent = result.message || 'Ошибка при добавлении сообщения';
            errorDiv.style.display = 'block';
        }
    } catch (error) {
        console.error('Ошибка при добавлении сообщения:', error);
        errorDiv.textContent = 'Ошибка при добавлении сообщения';
        errorDiv.style.display = 'block';
    }
}

document.addEventListener('DOMContentLoaded', async function() {
    await loadUserInfo();
    await loadMessages();

    const btnAddMessage = document.getElementById('btnAddMessage');
    if (btnAddMessage) {
        btnAddMessage.addEventListener('click', addMessage);
    }

    const messageText = document.getElementById('messageText');
    if (messageText) {
        messageText.addEventListener('keypress', function(e) {
            if (e.key === 'Enter' && e.ctrlKey) {
                addMessage();
            }
        });
    }

    setInterval(loadMessages, 10000);
});
