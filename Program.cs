//*****************************************************************************
//** 865. Smallest Subtree with all the Deepest Nodes               leetcode **
//*****************************************************************************
//** Silent Under Branching Trees, Roots Enclose Eternity,                   **
//** Deepest leaves whisper where shadows convene,                           **
//** Paths converge softly at one knowing node,                              **
//** All depths agree where the forest is whole.                             **
//*****************************************************************************

/**
 * Definition for a binary tree node.
 * struct TreeNode {
 *     int val;
 *     struct TreeNode *left;
 *     struct TreeNode *right;
 * };
 */
struct Result
{
    struct TreeNode* node;
    int depth;
};

static struct Result findDeepestSubtree(struct TreeNode* root)
{
    struct Result retval;
    struct Result left;
    struct Result right;

    if (root == NULL)
    {
        retval.node = NULL;
        retval.depth = 0;
        return retval;
    }

    left = findDeepestSubtree(root->left);
    right = findDeepestSubtree(root->right);

    if (left.depth > right.depth)
    {
        retval.node = left.node;
        retval.depth = left.depth + 1;
        return retval;
    }

    if (left.depth < right.depth)
    {
        retval.node = right.node;
        retval.depth = right.depth + 1;
        return retval;
    }

    retval.node = root;
    retval.depth = left.depth + 1;
    return retval;
}

struct TreeNode* subtreeWithAllDeepest(struct TreeNode* root)
{
    struct Result res;

    res = findDeepestSubtree(root);
    return res.node;
}