(function () {
    async function postJson(url, payload, options) {
        const unauthorizedRedirectPath = options && options.unauthorizedRedirectPath
            ? options.unauthorizedRedirectPath
            : '/account/login';

        const response = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(payload)
        });

        if (response.status === 401) {
            window.location.href = unauthorizedRedirectPath + '?returnUrl=' + encodeURIComponent(window.location.pathname + window.location.search);
            return null;
        }

        const data = await response.json();
        if (!response.ok) {
            throw new Error(data.error || 'Request failed.');
        }

        return data;
    }

    function escapeHtml(value) {
        return String(value)
            .replaceAll('&', '&amp;')
            .replaceAll('<', '&lt;')
            .replaceAll('>', '&gt;')
            .replaceAll('"', '&quot;')
            .replaceAll("'", '&#39;');
    }

    function updateCounter(selector, postId, value) {
        document.querySelectorAll(selector + '[data-post-id="' + postId + '"]')
            .forEach(function (node) {
                node.textContent = value;
            });
    }

    function renderNewPostCard(data) {
        const author = data.author || {};
        const displayName = escapeHtml(author.displayName || '');
        const username = escapeHtml(author.username || '');
        const avatarUrl = escapeHtml(author.avatarUrl || '/src/green-toad-wink.svg');
        const postUrl = '/feed/post/' + data.postId;
        const profileUrl = '/profile/' + encodeURIComponent(author.username || '');
        const relativeTime = escapeHtml(data.relativeTime || 'just now');

        return [
            '<div class="bg-white shadow-sm p-6" data-post-id="' + data.postId + '">',
            '<div class="flex items-start space-x-3">',
            '<img src="' + avatarUrl + '" alt="User" class="w-16 h-16 rounded-full">',
            '<div class="flex-1">',
            '<div class="flex items-center space-x-2">',
            '<h4 class="font-semibold text-swamp-900">' + displayName + '</h4>',
            '<a href="' + profileUrl + '" class="text-sm text-swamp-500 hover:text-swamp-700">@' + username + '</a>',
            '<span class="text-swamp-500">•</span>',
            '<a href="' + postUrl + '" class="text-sm text-swamp-500 hover:text-swamp-700">' + relativeTime + '</a>',
            '</div>',
            '<p class="mt-2 text-swamp-700">' + data.contentHtml + '</p>',
            '<div class="mt-4 flex items-center space-x-6 text-swamp-500">',
            '<a href="' + postUrl + '" class="flex items-center space-x-2 hover:text-swamp-600">',
            '<svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">',
            '<path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 12h.01M12 12h.01M16 12h.01M21 12c0 4.418-4.03 8-9 8a9.863 9.863 0 01-4.255-.949L3 20l1.395-3.72C3.512 15.042 3 13.574 3 12c0-4.418 4.03-8 9-8s9 3.582 9 8z"></path>',
            '</svg>',
            '<span><span class="js-comments-count" data-post-id="' + data.postId + '">0</span> Answers</span>',
            '</a>',
            '<button type="button" class="js-reribb-button flex items-center space-x-2 hover:text-swamp-600" data-post-id="' + data.postId + '">',
            '<svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">',
            '<path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15"></path>',
            '</svg>',
            '<span><span class="js-reribbs-count" data-post-id="' + data.postId + '">0</span> Reribbs</span>',
            '</button>',
            '</div>',
            '</div>',
            '</div>',
            '</div>'
        ].join('');
    }

    function initCreatePost() {
        const form = document.getElementById('createPostForm');
        if (!form) {
            return;
        }

        const contentInput = document.getElementById('newPostContent');
        const errorNode = document.getElementById('createPostError');
        const feedItems = document.getElementById('feedItems');
        const modal = document.getElementById('postModal');
        const closeButton = document.getElementById('closePostModalButton');

        if (!contentInput || !errorNode) {
            return;
        }

        function closePostModalSafe() {
            if (typeof window.closePostModal === 'function') {
                window.closePostModal();
                return;
            }

            if (modal) {
                modal.classList.add('hidden');
            }
        }

        if (closeButton) {
            closeButton.addEventListener('click', function () {
                closePostModalSafe();
            });
        }

        form.addEventListener('submit', async function (event) {
            event.preventDefault();
            errorNode.classList.add('hidden');

            try {
                const payload = {
                    content: contentInput.value
                };

                const data = await postJson('/api/posts', payload);
                if (!data) {
                    return;
                }

                if (feedItems) {
                    const emptyState = document.getElementById('feedEmptyState');
                    if (emptyState) {
                        emptyState.remove();
                    }

                    const html = renderNewPostCard(data);
                    feedItems.insertAdjacentHTML('afterbegin', html);
                    contentInput.value = '';
                    closePostModalSafe();
                } else {
                    window.location.href = '/feed/post/' + data.postId;
                }
            } catch (error) {
                errorNode.textContent = error.message;
                errorNode.classList.remove('hidden');
            }
        });
    }

    function initReribb() {
        document.addEventListener('click', async function (event) {
            const button = event.target.closest('.js-reribb-button');
            if (!button) {
                return;
            }

            event.preventDefault();

            try {
                button.disabled = true;
                const postId = Number(button.getAttribute('data-post-id'));
                const data = await postJson('/api/interactions/reribb', { postId: postId });
                if (!data) {
                    return;
                }

                updateCounter('.js-reribbs-count', postId, data.reribbsCount);
            } catch (error) {
                alert(error.message);
            } finally {
                button.disabled = false;
            }
        });
    }

    function initAnswer() {
        const button = document.getElementById('sendAnswerButton');
        if (!button) {
            return;
        }

        const input = document.getElementById('answerContent');
        const errorNode = document.getElementById('answerError');
        const answersList = document.getElementById('answersList');

        button.addEventListener('click', async function () {
            errorNode.classList.add('hidden');

            try {
                button.disabled = true;

                const postId = Number(button.getAttribute('data-post-id'));
                const data = await postJson(
                    '/api/interactions/answer',
                    {
                        postId: postId,
                        content: input.value
                    },
                    {
                        unauthorizedRedirectPath: '/account/register'
                    });

                if (!data) {
                    return;
                }

                updateCounter('.js-comments-count', postId, data.commentsCount);

                const answer = data.answer;
                const html = [
                    '<div class="bg-white pl-6 py-4 relative">',
                    '<div class="absolute left-0 top-0 bottom-0 w-1 bg-swamp-500"></div>',
                    '<div class="flex items-start space-x-3">',
                    '<img src="' + escapeHtml(answer.avatarUrl || '/src/green-toad-wink.svg') + '" alt="User" class="w-12 h-12 rounded-full">',
                    '<div class="flex-1">',
                    '<div class="flex items-center space-x-2">',
                    '<h4 class="font-semibold text-swamp-900">' + escapeHtml(answer.displayName || '') + '</h4>',
                    '<span class="text-sm text-swamp-500">@' + escapeHtml(answer.username || '') + '</span>',
                    '<span class="text-swamp-500">•</span>',
                    '<span class="text-sm text-swamp-500">just now</span>',
                    '</div>',
                    '<p class="mt-2 text-swamp-700">' + escapeHtml(answer.content || '') + '</p>',
                    '</div>',
                    '</div>',
                    '</div>'
                ].join('');

                answersList.insertAdjacentHTML('beforeend', html);
                input.value = '';
            } catch (error) {
                errorNode.textContent = error.message;
                errorNode.classList.remove('hidden');
            } finally {
                button.disabled = false;
            }
        });
    }

    initCreatePost();
    initReribb();
    initAnswer();
})();
